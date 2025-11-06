using SmartCity.Core.Entities;
using SmartCity.Core.Enums;
using SmartCity.Core.Events;
using SmartCity.Core.Interfaces;
using System.Linq;

namespace SmartCity.Core.Services
{
    public class TrafficService : Service, IAlertable
    {
        private readonly double _maxDensity;

        public event AlertRaisedEventHandler? AlertRaised;

        public TrafficService(int id, double maxDensity)
            : base(id, "Traffic", ServiceType.Traffic)
        {
            _maxDensity = maxDensity;
        }

        public override bool CheckCondition()
        {
            if (!Sensors.Any()) return false;
            return Sensors.Any(s => s.Check() && s.CurrentValue > _maxDensity);
        }

        public override void Respond(string districtName)
        {
            if (!CheckCondition()) return;

            System.Console.WriteLine($"Traffic congestion in {districtName}. Dispatching police units...");

            RaiseAlert(
                districtName,
                this.ServiceType.ToString(),
                $"Traffic congestion detected in {districtName}"
            );
        }

        public void RaiseAlert(string districtName, string serviceType, string message)
        {
            AlertRaised?.Invoke(this, new AlertEventArgs(districtName, serviceType, message));
        }
    }
}
