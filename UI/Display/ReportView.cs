using System;
using SmartCity.Data.DataContext;

namespace SmartCity.UI.Display
{
    public class ReportView
    {
        private readonly CityContext _context;

        public ReportView(CityContext context)
        {
            _context = context;
        }

        public void Show()
        {
            Console.Clear();
            Console.WriteLine("=== CITY REPORTS ===");
            foreach (var report in _context.Reports.GetAll())
            {
                Console.WriteLine($"{report.Timestamp:HH:mm:ss} | {report.DistrictName} | {report.ServiceType} | {report.Status} | {report.ResponseTime}s");
            }
        }
    }
}
