using System;
using System.Text.Json.Serialization;

namespace SmartCity.Core.Entities
{
    public class Report
    {
        [JsonConstructor]
        public Report(int id, string districtName, string serviceType, double responseTime, string status, int vehicleId)
        {
            Id = id;
            DistrictName = districtName;
            ServiceType = serviceType;
            ResponseTime = responseTime;
            Status = status;
            VehicleId = vehicleId;
            Timestamp = DateTime.UtcNow;
        }

        public int Id { get; set; }
        public string DistrictName { get; set; }
        public string ServiceType { get; set; }
        public DateTime Timestamp { get; set; }
        public double ResponseTime { get; set; }
        public string Status { get; set; }
        public int VehicleId { get; set; }

        // Parameterless constructor required for deserialization
        public Report() { }
    }
}
