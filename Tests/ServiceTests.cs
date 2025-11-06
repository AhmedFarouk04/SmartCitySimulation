using SmartCity.Core.Entities;
using SmartCity.Core.Services;
using Xunit;

namespace SmartCity.Tests
{
    public class ServiceTests
    {
        [Fact]
        public void ElectricityService_ShouldDetectOverVoltage()
        {
            var service = new ElectricityService(1, 220);
            var sensor = new Sensor<double>("V1", "Voltage", v => v > 220);
            sensor.UpdateValue(250);
            service.AddSensor(sensor);
            var result = service.CheckCondition();
            Assert.True(result);
        }

        [Fact]
        public void WaterService_ShouldDetectLowPressure()
        {
            var service = new WaterService(2, 40);
            var sensor = new Sensor<double>("P1", "Pressure", v => v < 40);
            sensor.UpdateValue(30);
            service.AddSensor(sensor);
            var result = service.CheckCondition();
            Assert.True(result);
        }

        [Fact]
        public void TrafficService_ShouldDetectHighDensity()
        {
            var service = new TrafficService(3, 70);
            var sensor = new Sensor<double>("T1", "Density", v => v > 70);
            sensor.UpdateValue(90);
            service.AddSensor(sensor);
            var result = service.CheckCondition();
            Assert.True(result);
        }
    }
}
