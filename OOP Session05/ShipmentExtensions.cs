using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session05
{
    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            return $"Tracking Code: {shipment.TrackingCode}, " +
                   $"Shipment Type: {shipment.GetType().Name}, " +
                   $"Weight: {shipment.Weight}, " +
                   $"Tracking Status: {shipment.TrackingStatus}";
        }
        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment.TrackingStatus == "Delivered";
        }
    }
}
