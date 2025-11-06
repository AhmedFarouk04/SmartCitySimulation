using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using SmartCity.Core.Entities;
using SmartCity.Data.DataContext;

namespace SmartCity.Data.Persistence
{
    public class JsonStorage
    {
        private readonly string _basePath;

        public JsonStorage()
        {
            _basePath = Path.Combine(AppContext.BaseDirectory, "DataFiles");
            if (!Directory.Exists(_basePath))
                Directory.CreateDirectory(_basePath);
        }

        private string GetFilePath(string fileName) => Path.Combine(_basePath, fileName);

        public void SaveReports(IEnumerable<Report> reports)
        {
            string filePath = GetFilePath("city_reports.json");

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            string json = JsonSerializer.Serialize(reports, options);
            File.WriteAllText(filePath, json);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[DATA] Reports saved successfully to {filePath}");
            Console.ResetColor();
        }

        public List<Report> LoadReports()
        {
            string filePath = GetFilePath("city_reports.json");
            if (!File.Exists(filePath))
                return new List<Report>();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true, // ✅ يخلي القراءة تتجاهل اختلاف الحروف الكبيرة/الصغيرة
                IncludeFields = true                // ✅ يضمن تحميل أي data محفوظة كـ fields
            };

            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<Report>>(json, options) ?? new List<Report>();
        }

    }
}
