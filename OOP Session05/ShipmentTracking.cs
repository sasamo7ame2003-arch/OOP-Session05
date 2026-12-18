using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session05
{
    public abstract partial class Shipment
    {
        private string TrackingStatusField = "Pending";


        public string TrackingStatus
        {
            get { return TrackingStatusField; }
        }
        public void UpdateTrackingStatus(string newStatus)
        {
            TrackingStatusField = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        public string GetTrackingStatus()
        {
            return TrackingStatusField;
        }
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
}
