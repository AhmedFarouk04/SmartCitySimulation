using SmartCity.Core.Entities;
using SmartCity.Core.Enums;
using SmartCity.Core.Events;
using SmartCity.Core.Interfaces;
using SmartCity.Core.Services;
using SmartCity.Data.DataContext;
using SmartCity.Logic.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartCity.Logic.Controllers
{
    public class ServiceController : IReportable
    {
        private readonly CityContext _context;
        private readonly List<Service> _services;
        private readonly VehicleController _vehicleController;
        private readonly ILogger _logger;

        public event AlertRaisedEventHandler? AlertReceived;

        public ServiceController(CityContext context, List<Service> services, VehicleController vehicleController)
        {
            _context = context;
            _services = services;
            _vehicleController = vehicleController;
            _logger = new ConsoleLogger();
            SubscribeToServices();
        }

        private void SubscribeToServices()
        {
            foreach (var service in _services)
            {
                if (service is IAlertable alertable)
                    alertable.AlertRaised += HandleAlert;
            }
        }

        private void HandleAlert(object sender, AlertEventArgs e)
        {
            AlertReceived?.Invoke(this, e);

            // تحويل النص إلى Enum آمن
            var parsedType = Enum.TryParse<ServiceType>(e.ServiceType, out var serviceType)
                ? serviceType
                : ServiceType.Traffic;

            // ✅ نمرر كـ String (الحل السريع الآمن)
            var vehicle = _vehicleController.AssignVehicle(parsedType.ToString());

            var report = new Report(
                _context.Reports.GetAll().Count() + 1,
                e.DistrictName,
                e.ServiceType,
                new Random().Next(3, 15),
                "Resolved",
                vehicle.Id
            );

            GenerateReport(report);
            _logger.LogInfo($"Report generated for {e.ServiceType} in {e.DistrictName}");
        }

        public void GenerateReport(Report report)
        {
            if (report == null) return;
            _context.Reports.Add(report);
        }

        public void RunChecks()
        {
            foreach (var service in _services.Where(s => s.IsActive))
            {
                if (service.CheckCondition())
                {
                    service.Respond("Unknown District");
                }
            }
        }
    }
}
