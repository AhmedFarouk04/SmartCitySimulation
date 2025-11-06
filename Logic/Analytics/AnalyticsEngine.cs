using System;
using System.Collections.Generic;
using System.Linq;
using SmartCity.Core.Entities;
using SmartCity.Data.DataContext;

namespace SmartCity.Logic.Analytics
{
    public class AnalyticsEngine
    {
        private readonly CityContext _context;

        public AnalyticsEngine(CityContext context)
        {
            _context = context;
        }

        public IEnumerable<(string District, int AlertsCount)> GetAlertsPerDistrict()
        {
            return _context.Reports
                .GetAll()
                .GroupBy(r => r.DistrictName)
                .Select(g => (g.Key, g.Count()))
                .OrderByDescending(x => x.Item2);
        }

        public IEnumerable<(string ServiceType, int Count)> GetAlertsPerService()
        {
            return _context.Reports
                .GetAll()
                .GroupBy(r => r.ServiceType)
                .Select(g => (g.Key, g.Count()))
                .OrderByDescending(x => x.Item2);
        }

        public double GetAverageResponseTime()
        {
            var reports = _context.Reports.GetAll().ToList();
            return reports.Count == 0 ? 0 : reports.Average(r => r.ResponseTime);
        }

        public (string District, double AvgResponse) GetFastestDistrict()
        {
            var query = _context.Reports
                .GetAll()
                .GroupBy(r => r.DistrictName)
                .Select(g => new
                {
                    District = g.Key,
                    Avg = g.Average(x => x.ResponseTime)
                })
                .OrderBy(x => x.Avg)
                .FirstOrDefault();

            return query == null ? ("None", 0) : (query.District, query.Avg);
        }

        public (string District, double AvgResponse) GetSlowestDistrict()
        {
            var query = _context.Reports
                .GetAll()
                .GroupBy(r => r.DistrictName)
                .Select(g => new
                {
                    District = g.Key,
                    Avg = g.Average(x => x.ResponseTime)
                })
                .OrderByDescending(x => x.Avg)
                .FirstOrDefault();

            return query == null ? ("None", 0) : (query.District, query.Avg);
        }

        public void DisplaySummary()
        {
            var avg = GetAverageResponseTime();
            var fastest = GetFastestDistrict();
            var slowest = GetSlowestDistrict();
            var perDistrict = GetAlertsPerDistrict();
            var perService = GetAlertsPerService();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== SMART CITY PERFORMANCE SUMMARY ===");
            Console.ResetColor();

            Console.WriteLine($"Average Response Time: {avg:F2} sec");
            Console.WriteLine($"Fastest District: {fastest.District} ({fastest.AvgResponse:F2}s)");
            Console.WriteLine($"Slowest District: {slowest.District} ({slowest.AvgResponse:F2}s)");
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Alerts by District:");
            Console.ResetColor();
            foreach (var d in perDistrict)
                Console.WriteLine($"- {d.District}: {d.AlertsCount}");

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Alerts by Service:");
            Console.ResetColor();
            foreach (var s in perService)
                Console.WriteLine($"- {s.ServiceType}: {s.Count}");
        }
    }
}
