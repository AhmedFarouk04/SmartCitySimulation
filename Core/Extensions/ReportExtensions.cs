using System.Collections.Generic;
using System.Linq;
using SmartCity.Core.Entities;

namespace SmartCity.Core.Extensions
{
    public static class ReportExtensions
    {
        public static double AverageResponseTime(this IEnumerable<Report> reports)
        {
            if (reports == null || !reports.Any()) return 0;
            return reports.Average(r => r.ResponseTime);
        }

        public static IEnumerable<Report> GetSuccessfulReports(this IEnumerable<Report> reports)
        {
            return reports.Where(r => r.Status == "Resolved");
        }

        public static IEnumerable<Report> GetFailedReports(this IEnumerable<Report> reports)
        {
            return reports.Where(r => r.Status != "Resolved");
        }
    }
}
