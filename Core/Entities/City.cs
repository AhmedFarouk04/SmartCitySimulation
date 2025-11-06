
namespace SmartCity.Core.Entities
{
    public class City
    {
        private readonly List<District> _districts;
        private readonly List<Report> _reports;

        public string Name { get; private set; }
        public bool SimulationActive { get; private set; }
        public IReadOnlyCollection<District> Districts => _districts.AsReadOnly();
        public IReadOnlyCollection<Report> Reports => _reports.AsReadOnly();

        public City(string name)
        {
            Name = name;
            _districts = new List<District>();
            _reports = new List<Report>();
        }

        public void AddDistrict(District district)
        {
            if (district == null) return;
            _districts.Add(district);
        }

        public void AddReport(Report report)
        {
            if (report == null) return;
            _reports.Add(report);
        }

        public void StartSimulation() => SimulationActive = true;
        public void StopSimulation() => SimulationActive = false;
    }
}
