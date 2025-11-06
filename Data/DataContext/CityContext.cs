using System.Collections.Generic;
using SmartCity.Core.Entities;
using SmartCity.Data.Repositories;

namespace SmartCity.Data.DataContext
{
    public class CityContext
    {
        public DistrictRepository Districts { get; private set; }
        public ReportRepository Reports { get; private set; }
        public List<Vehicle> Vehicles { get; private set; }

        public CityContext()
        {
            Districts = new DistrictRepository();
            Reports = new ReportRepository();
            Vehicles = new List<Vehicle>();
        }
    }
}
