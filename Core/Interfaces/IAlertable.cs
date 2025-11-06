using SmartCity.Core.Events;

namespace SmartCity.Core.Interfaces
{
    public interface IAlertable
    {
        event AlertRaisedEventHandler? AlertRaised;
        void RaiseAlert(string districtName, string serviceType, string message);
    }
}
