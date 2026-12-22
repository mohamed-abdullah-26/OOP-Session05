using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session05.Smart_Delivery_Management_System
{
    internal static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string shipmentType = shipment switch
            {
                PriorityInternationalShipment => "PriorityInternational",
                InternationalShipment => "International",
                ExpressShipment => "Express",
                StandardShipment => "Standard",
                CompletedShipment => "Completed",
                _ => "Shipment"
            };

            return $"{shipment.TrackingCode} | {shipmentType} | {shipment.Weight} KG | {shipment.TrackingStatus}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return string.Equals(shipment.TrackingStatus, "Delivered", StringComparison.OrdinalIgnoreCase);
        }
    }
}
