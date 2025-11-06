using System;

namespace SmartCity.Core.Events
{
    public delegate void AlertRaisedEventHandler(object sender, AlertEventArgs e);

    public class AlertEventArgs : EventArgs
    {
        public string DistrictName { get; }
        public string ServiceType { get; }
        public string Message { get; }

        public AlertEventArgs(string districtName, string serviceType, string message)
        {
            DistrictName = districtName;
            ServiceType = serviceType;
            Message = message;
        }
    }
}
