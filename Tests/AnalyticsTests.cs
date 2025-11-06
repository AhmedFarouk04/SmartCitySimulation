using System.Collections.Generic;
using SmartCity.Core.Entities;
using SmartCity.Data.DataContext;
using SmartCity.Logic.Analytics;
using Xunit;

namespace SmartCity.Tests
{
    public class AnalyticsTests
    {
        [Fact]
        public void GetAverageResponseTime_ShouldReturnCorrectValue()
        {
            var context = new CityContext();
            context.Reports.Add(new Report(1, "North", "Water", 10, "Resolved", 1));
            context.Reports.Add(new Report(2, "East", "Electricity", 20, "Resolved", 2));

            var analytics = new AnalyticsEngine(context);
            var avg = analytics.GetAverageResponseTime();

            Assert.Equal(15, avg, 1);
        }

        [Fact]
        public void GetAlertsPerDistrict_ShouldGroupReportsCorrectly()
        {
            var context = new CityContext();
            context.Reports.Add(new Report(1, "North", "Water", 10, "Resolved", 1));
            context.Reports.Add(new Report(2, "North", "Electricity", 20, "Resolved", 2));
            context.Reports.Add(new Report(3, "East", "Traffic", 30, "Resolved", 3));

            var analytics = new AnalyticsEngine(context);
            var result = analytics.GetAlertsPerDistrict();

            Assert.Collection(result,
                d1 => Assert.Equal("North", d1.District),
                d2 => Assert.Equal("East", d2.District)
            );
        }
    }
}
