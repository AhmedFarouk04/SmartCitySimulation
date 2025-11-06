using SmartCity.Core.Enums;
using System;

namespace SmartCity.Core.Entities
{
    public class Vehicle
    {
        public int Id { get; private set; }
        public VehicleType Type { get; private set; }
        public VehicleStatus Status { get; private set; }
        public string? AssignedDistrict { get; private set; }
        public DateTime LastUsed { get; private set; }

        public Vehicle(int id, VehicleType type)
        {
            Id = id;
            Type = type;
            Status = VehicleStatus.Available;
        }

        public void Dispatch(string district)
        {
            if (Status == VehicleStatus.Busy) return;
            AssignedDistrict = district;
            Status = VehicleStatus.Busy;
            LastUsed = DateTime.UtcNow;
        }

        public void MarkAsAvailable()
        {
            Status = VehicleStatus.Available;
            AssignedDistrict = null;
        }
    }
}
