using System;
using System.Collections.Generic;
using System.Linq;
using SmartCity.Core.Entities;
using SmartCity.Core.Enums;
using SmartCity.Core.Interfaces;
using SmartCity.Core.Services;
using SmartCity.Data.DataContext;
using SmartCity.Data.Persistence;
using SmartCity.Logic.Analytics;
using SmartCity.Logic.Controllers;
using SmartCity.Logic.Logging;

namespace SmartCity.Logic.Simulation
{
    public class SimulationEngine
    {
        private readonly CityContext _context;
        private readonly ServiceController _serviceController;
        private readonly VehicleController _vehicleController;
        private readonly AnalyticsEngine _analyticsEngine;
        private readonly City _city;
        private readonly Random _random;
        private readonly ILogger _logger;
        private readonly JsonStorage _storage;

        public SimulationEngine(CityContext context, City city, List<Service> services)
        {
            _context = context;
            _city = city;
            _vehicleController = new VehicleController(context.Vehicles);
            _serviceController = new ServiceController(context, services, _vehicleController);
            _analyticsEngine = new AnalyticsEngine(context);
            _random = new Random();
            _logger = new ConsoleLogger();
            _storage = new JsonStorage();
        }

        public void InitializeCity()
        {
            _logger.LogInfo("Initializing city structure and services...");
            var districtNames = new[] { "Downtown", "North", "South", "East", "West" };
            int id = 1;
            foreach (var name in districtNames)
            {
                var district = new District(id++, name);
                var electricity = new ElectricityService(id * 10, 220);
                var water = new WaterService(id * 10 + 1, 40);
                var traffic = new TrafficService(id * 10 + 2, 70);
                var emergency = new EmergencyService(id * 10 + 3, 100);
                AddSensors(electricity, "Voltage", 100, 300);
                AddSensors(water, "Pressure", 20, 80);
                AddSensors(traffic, "Density", 30, 90);
                AddSensors(emergency, "Temperature", 60, 120);
                district.AddService(electricity);
                district.AddService(water);
                district.AddService(traffic);
                district.AddService(emergency);
                _city.AddDistrict(district);
                _context.Districts.Add(district);
                _logger.LogInfo($"District '{district.Name}' initialized with full services.");
            }
            _context.Vehicles.Add(new Vehicle(1, VehicleType.Maintenance));
            _context.Vehicles.Add(new Vehicle(2, VehicleType.FireTruck));
            _context.Vehicles.Add(new Vehicle(3, VehicleType.Police));
            _context.Vehicles.Add(new Vehicle(4, VehicleType.Ambulance));
            _logger.LogInfo("All vehicles and districts registered successfully.");
        }

        private void AddSensors(Service service, string type, double min, double max)
        {
            for (int i = 0; i < 3; i++)
            {
                var sensor = new Sensor<double>($"{type}-{i + 1}", type, v => v < min || v > max);
                sensor.UpdateValue(_random.NextDouble() * (max - min) + min);
                service.AddSensor(sensor);
            }
        }

        public void RunSimulationCycle()
        {
            _logger.LogInfo("Starting new simulation cycle...");
            foreach (var district in _city.Districts)
            {
                foreach (var service in district.Services)
                {
                    foreach (var sensor in service.Sensors)
                    {
                        var newValue = _random.NextDouble() * 200;
                        sensor.UpdateValue(newValue);
                    }
                    if (service.CheckCondition())
                    {
                        _logger.LogWarning($"{service.Name} anomaly detected in {district.Name}");
                        service.Respond(district.Name);
                        var responseTime = new Random().Next(3, 15);
                        var report = new Report(_context.Reports.GetAll().Count() + 1, district.Name, service.Name, responseTime, "Resolved", 1);
                        _context.Reports.Add(report);
                    }
                }
            }
            _logger.LogInfo("Cycle completed successfully.");
        }

        public void DisplayAnalytics()
        {
            _logger.LogInfo("Generating analytics summary...");
            _analyticsEngine.DisplaySummary();
            _logger.LogInfo("Analytics summary displayed successfully.");
        }

        public void Start(int cycles)
        {
            _logger.LogInfo($"Starting simulation for city '{_city.Name}' with {cycles} cycles.");
            _city.StartSimulation();
            for (int i = 0; i < cycles; i++)
            {
                try
                {
                    _logger.LogInfo($"Running cycle {i + 1}/{cycles}...");
                    RunSimulationCycle();
                    System.Threading.Thread.Sleep(500);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error during cycle {i + 1}: {ex.Message}");
                }
            }
            _city.StopSimulation();
            _logger.LogInfo("Simulation completed. Displaying final analytics...");
            DisplayAnalytics();
            _storage.SaveReports(_context.Reports.GetAll());
            _logger.LogInfo("Reports successfully saved to JSON file.");
            _logger.LogInfo("Simulation ended successfully.");
        }
    }
}
