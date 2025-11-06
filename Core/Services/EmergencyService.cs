using SmartCity.Core.Entities;
using SmartCity.Core.Enums;
using System.Linq;

namespace SmartCity.Core.Services
{
    public class EmergencyService : Service
    {
        private readonly double _criticalTemp;

        public EmergencyService(int id, double criticalTemp)
            : base(id, "Emergency", ServiceType.Emergency)
        {
            _criticalTemp = criticalTemp;
        }

        public override bool CheckCondition()
        {
            if (!Sensors.Any()) return false;
            return Sensors.Any(s => s.Check() && s.CurrentValue >= _criticalTemp);
        }

        public override void Respond(string district)
        {
            if (!CheckCondition()) return;
            System.Console.WriteLine($"Emergency detected in {district}. Dispatching fire truck and ambulance...");
        }
    }
}
