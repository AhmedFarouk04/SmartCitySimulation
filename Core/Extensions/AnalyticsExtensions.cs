using System.Collections.Generic;
using System.Linq;
using SmartCity.Core.Entities;

namespace SmartCity.Core.Extensions
{
    public static class AnalyticsExtensions
    {
        public static string TopDistrictByAlerts(this IEnumerable<Report> reports)
        {
            return reports
                .GroupBy(r => r.DistrictName)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault() ?? "None";
        }

        public static string TopServiceByAlerts(this IEnumerable<Report> reports)
        {
            return reports
                .GroupBy(r => r.ServiceType)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault() ?? "None";
        }

        public static double GetMaxResponseTime(this IEnumerable<Report> reports)
        {
            if (!reports.Any()) return 0;
            return reports.Max(r => r.ResponseTime);
        }

        public static double GetMinResponseTime(this IEnumerable<Report> reports)
        {
            if (!reports.Any()) return 0;
            return reports.Min(r => r.ResponseTime);
        }
    }
}
