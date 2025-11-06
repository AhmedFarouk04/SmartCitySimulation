using SmartCity.Core.Entities;
using Xunit;

namespace SmartCity.Tests
{
    public class SensorTests
    {
        [Fact]
        public void Sensor_ShouldRaiseAlert_WhenConditionTrue()
        {
            var sensor = new Sensor<double>("S1", "Temperature", v => v > 80);
            sensor.UpdateValue(90);
            var result = sensor.Check();
            Assert.True(result);
        }

        [Fact]
        public void Sensor_ShouldNotRaiseAlert_WhenConditionFalse()
        {
            var sensor = new Sensor<double>("S2", "Temperature", v => v > 80);
            sensor.UpdateValue(60);
            var result = sensor.Check();
            Assert.False(result);
        }

        [Fact]
        public void Sensor_ShouldUpdateValueProperly()
        {
            var sensor = new Sensor<double>("S3", "Pressure", v => v > 10);
            sensor.UpdateValue(50);
            Assert.Equal(50, sensor.CurrentValue);
        }
    }
}
