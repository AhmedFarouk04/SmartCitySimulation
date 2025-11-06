using SmartCity.Core.Enums;
using SmartCity.Core.Entities;

namespace SmartCity.Core.Interfaces
{
    public interface IService
    {
        int Id { get; }
        string Name { get; }
        ServiceType Type { get; }
        bool IsActive { get; }

        void AddSensor(Sensor<double> sensor);
        bool CheckCondition();
        void Respond(string district);
    }
}
