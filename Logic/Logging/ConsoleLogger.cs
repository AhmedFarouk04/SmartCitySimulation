using System;
using SmartCity.Core.Interfaces;

namespace SmartCity.Logic.Logging
{
    public class ConsoleLogger : ILogger
    {
        private readonly object _lock = new();

        public void LogInfo(string message)
        {
            lock (_lock)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[INFO] {DateTime.Now:HH:mm:ss}  {message}");
                Console.ResetColor();
            }
        }

        public void LogWarning(string message)
        {
            lock (_lock)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"[WARN] {DateTime.Now:HH:mm:ss}  {message}");
                Console.ResetColor();
            }
        }

        public void LogError(string message)
        {
            lock (_lock)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ERROR] {DateTime.Now:HH:mm:ss}  {message}");
                Console.ResetColor();
            }
        }
    }
}
