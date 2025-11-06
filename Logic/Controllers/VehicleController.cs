using System.Collections.Generic;
using System.Linq;
using SmartCity.Core.Entities;
using SmartCity.Core.Enums;

namespace SmartCity.Logic.Controllers
{
    public class VehicleController
    {
        private readonly List<Vehicle> _vehicles;

        public VehicleController(List<Vehicle> vehicles)
        {
            _vehicles = vehicles;
        }

        public Vehicle AssignVehicle(string serviceType)
        {
            VehicleType type = VehicleType.Maintenance;

            switch (serviceType)
            {
                case "Electricity":
                case "Water":
                    type = VehicleType.Maintenance;
                    break;
                case "Traffic":
                    type = VehicleType.Police;
                    break;
                case "Emergency":
                    type = VehicleType.FireTruck;
                    break;
            }

            var vehicle = _vehicles.FirstOrDefault(v => v.Type == type && v.Status == VehicleStatus.Available);
            if (vehicle == null) return new Vehicle(0, type);

            vehicle.Dispatch("Auto Assigned");
            return vehicle;
        }

        public void ReleaseVehicle(int id)
        {
            var vehicle = _vehicles.FirstOrDefault(v => v.Id == id);
            if (vehicle == null) return;
            vehicle.MarkAsAvailable();
        }

        public IEnumerable<Vehicle> GetAvailableVehicles()
        {
            return _vehicles.Where(v => v.Status == VehicleStatus.Available);
        }
    }
}
