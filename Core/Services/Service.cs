using SmartCity.Core.Entities;
using SmartCity.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartCity.Core.Services
{
    public abstract class Service
    {
        private readonly List<Sensor<double>> _sensors;

        public int Id { get; private set; }
        public string Name { get; private set; }

        public ServiceType Type { get; private set; }

        // ✅ alias لحل التوافق
        public ServiceType ServiceType => Type;

        public bool IsActive { get; private set; }
        public IReadOnlyCollection<Sensor<double>> Sensors => _sensors.AsReadOnly();

        protected Service(int id, string name, ServiceType type)
        {
            Id = id;
            Name = name;
            Type = type;
            _sensors = new List<Sensor<double>>();
            IsActive = true;
        }

        public void AddSensor(Sensor<double> sensor)
        {
            if (sensor == null) return;
            _sensors.Add(sensor);
        }

        public void Deactivate() => IsActive = false;
        public void Activate() => IsActive = true;

        public abstract bool CheckCondition();
        public abstract void Respond(string district);
    }
}
