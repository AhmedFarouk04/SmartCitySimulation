using SmartCity.Core.Entities;
using SmartCity.Core.Enums;
using System.Linq;

namespace SmartCity.Core.Services
{
    public class ElectricityService : Service
    {
        private readonly double _maxVoltage;

        public ElectricityService(int id, double maxVoltage)
            : base(id, "Electricity", ServiceType.Electricity)
        {
            _maxVoltage = maxVoltage;
        }

        public override bool CheckCondition()
        {
            if (!Sensors.Any()) return false;
            return Sensors.Any(s => s.Check() && s.CurrentValue > _maxVoltage);
        }

        public override void Respond(string district)
        {
            if (!CheckCondition()) return;
            System.Console.WriteLine($"Power issue detected in {district}. Dispatching maintenance team...");
        }
    }
}
