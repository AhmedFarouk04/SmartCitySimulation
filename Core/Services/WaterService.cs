using SmartCity.Core.Entities;
using SmartCity.Core.Enums;
using System.Linq;

namespace SmartCity.Core.Services
{
    public class WaterService : Service
    {
        private readonly double _minPressure;

        public WaterService(int id, double minPressure)
            : base(id, "Water", ServiceType.Water)
        {
            _minPressure = minPressure;
        }

        public override bool CheckCondition()
        {
            if (!Sensors.Any()) return false;
            return Sensors.Any(s => s.Check() && s.CurrentValue < _minPressure);
        }

        public override void Respond(string district)
        {
            if (!CheckCondition()) return;
            System.Console.WriteLine($"Water pressure low in {district}. Dispatching maintenance unit...");
        }
    }
}
