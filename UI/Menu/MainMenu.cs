using System;
using SmartCity.Logic.Simulation;
using SmartCity.UI.Display;
using SmartCity.Data.Persistence;

namespace SmartCity.UI.Menu
{
    public class MainMenu
    {
        private readonly SimulationEngine _simulation;
        private readonly JsonStorage _storage;

        public MainMenu(SimulationEngine simulation)
        {
            _simulation = simulation;
            _storage = new JsonStorage();
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== SMART CITY MANAGEMENT SIMULATION ===");
                Console.WriteLine("1. Initialize City");
                Console.WriteLine("2. Run Simulation");
                Console.WriteLine("3. View Dashboard");
                Console.WriteLine("4. Load Previous Reports");
                Console.WriteLine("0. Exit");

                Console.Write("\nSelect an option: ");
                var key = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(key))
                {
                    Console.WriteLine("Invalid choice. Try again.");
                    continue;
                }

                switch (key)
                {
                    case "1":
                        _simulation.InitializeCity();
                        Console.WriteLine("City initialized successfully.");
                        break;

                    case "2":
                        Console.Write("Enter number of simulation cycles: ");
                        if (int.TryParse(Console.ReadLine(), out int cycles))
                        {
                            _simulation.Start(cycles);
                        }
                        else
                        {
                            Console.WriteLine("Invalid input.");
                        }
                        break;

                    case "3":
                        var dashboard = new Dashboard(_simulation);
                        dashboard.Show();
                        break;

                    case "4":
                        LoadPreviousReports();
                        break;

                    case "0":
                        Console.WriteLine("Exiting simulation...");
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }

                Console.WriteLine("\n--------------------------------------------");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        private void LoadPreviousReports()
        {
            Console.Clear();
            Console.WriteLine("=== REPORTS FILTER & SEARCH ===\n");

            var reports = _storage.LoadReports();
            if (reports.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(" No saved reports found.");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to return...");
                Console.ReadKey();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("1️ View All Reports");
            Console.WriteLine("2️ Filter by District");
            Console.WriteLine("3️ Filter by Service Type");
            Console.WriteLine("4️ Filter by Status");
            Console.WriteLine("0️ Return to Main Menu");
            Console.ResetColor();

            Console.Write("\nSelect an option: ");
            var choice = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(choice)) return;

            IEnumerable<SmartCity.Core.Entities.Report> filtered = reports;

            switch (choice)
            {
                case "1":
                    break;

                case "2":
                    Console.Write("\nEnter District name: ");
                    var district = Console.ReadLine()?.Trim();
                    filtered = reports.Where(r => r.DistrictName.Equals(district, StringComparison.OrdinalIgnoreCase));
                    break;

                case "3":
                    Console.Write("\nEnter Service Type: ");
                    var service = Console.ReadLine()?.Trim();
                    filtered = reports.Where(r => r.ServiceType.Equals(service, StringComparison.OrdinalIgnoreCase));
                    break;

                case "4":
                    Console.Write("\nEnter Status (Resolved / Pending / Failed): ");
                    var status = Console.ReadLine()?.Trim();
                    filtered = reports.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    return;
            }

            Console.Clear();
            Console.WriteLine("=== FILTERED REPORTS ===\n");

            if (!filtered.Any())
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No reports match your filter.");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to return...");
                Console.ReadKey();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(
                $"{"Time".PadRight(10)} | {"District".PadRight(12)} | {"Service".PadRight(12)} | {"Status".PadRight(10)} | {"Response(s)".PadRight(12)} | Vehicle"
            );
            Console.WriteLine(new string('-', 72));
            Console.ResetColor();

            foreach (var report in filtered)
            {
                var time = (report == null || report.Timestamp == default)
                    ? "N/A"
                    : report.Timestamp.ToString("HH:mm:ss"); var district = report?.DistrictName ?? "N/A";
                var service = report?.ServiceType ?? "N/A";
                var status = report?.Status ?? "N/A";
                var response = report != null ? report.ResponseTime.ToString("F2") : "0.00";
                var vehicle = report != null ? report.VehicleId.ToString() : "N/A";

                switch (status.ToLower())
                {
                    case "resolved": Console.ForegroundColor = ConsoleColor.Green; break;
                    case "pending": Console.ForegroundColor = ConsoleColor.Yellow; break;
                    case "failed": Console.ForegroundColor = ConsoleColor.Red; break;
                    default: Console.ForegroundColor = ConsoleColor.Gray; break;
                }

                Console.WriteLine(
                    $"{time.PadRight(10)} | {district.PadRight(12)} | {service.PadRight(12)} | {status.PadRight(10)} | {response.PadRight(12)} | {vehicle}"
                );

                Console.ResetColor();
            }


            Console.WriteLine("\n" + new string('=', 72));
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(" Filtered reports displayed successfully.");
            Console.ResetColor();

            Console.WriteLine("\nPress any key to return to Main Menu...");
            Console.ReadKey();
        }
    }
}
