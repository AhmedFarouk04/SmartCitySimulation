
using SmartCity.Core.Services;

namespace SmartCity.Core.Entities
{
    public class District
    {
        private readonly List<Service> _services;
        private readonly List<Sensor<double>> _sensors;
        private readonly List<Report> _reports;

        public int Id { get; private set; }
        public string Name { get; private set; }
        public IReadOnlyCollection<Service> Services => _services.AsReadOnly();
        public IReadOnlyCollection<Sensor<double>> Sensors => _sensors.AsReadOnly();
        public IReadOnlyCollection<Report> Reports => _reports.AsReadOnly();

        public District(int id, string name)
        {
            Id = id;
            Name = name;
            _services = new List<Service>();
            _sensors = new List<Sensor<double>>();
            _reports = new List<Report>();
        }

        public void AddService(Service service)
        {
            if (service == null) return;
            _services.Add(service);
        }

        public void AddSensor(Sensor<double> sensor)
        {
            if (sensor == null) return;
            _sensors.Add(sensor);
        }

        public void AddReport(Report report)
        {
            if (report == null) return;
            _reports.Add(report);
        }
    }
}
