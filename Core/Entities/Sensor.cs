using System;

namespace SmartCity.Core.Entities
{
    public class Sensor<T>
    {
        public string Id { get; private set; }
        public string Type { get; private set; }
        public T? CurrentValue { get; private set; }
        public Func<T, bool> AlertCondition { get; private set; }
        public DateTime LastChecked { get; private set; }

        public Sensor(string id, string type, Func<T, bool> condition)
        {
            Id = id;
            Type = type;
            AlertCondition = condition;
            LastChecked = DateTime.UtcNow;
        }

        public bool Check()
        {
            LastChecked = DateTime.UtcNow;
            if (CurrentValue == null || AlertCondition == null)
                return false;
            return AlertCondition.Invoke(CurrentValue);
        }

        public void UpdateValue(T newValue)
        {
            CurrentValue = newValue;
        }
    }
}
