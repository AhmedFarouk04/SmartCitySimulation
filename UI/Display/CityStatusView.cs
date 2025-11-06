using System;
using SmartCity.Logic.Simulation;

namespace SmartCity.UI.Display
{
    public class CityStatusView
    {
        private readonly SimulationEngine _simulation;

        public CityStatusView(SimulationEngine simulation)
        {
            _simulation = simulation;
        }

        public void Show()
        {
            Console.WriteLine("City simulation completed.");
            Console.WriteLine("Performance summary generated below:");
            _simulation.DisplayAnalytics();
        }
    }
}
