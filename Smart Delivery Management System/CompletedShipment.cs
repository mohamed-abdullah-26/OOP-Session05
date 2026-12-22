using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session05.Smart_Delivery_Management_System
{
    internal class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost()
        {
            return DeliveryFee + (Weight * 5m);
        }

        public override void printShipmentDetails()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost()} EGP");
        }
    }
}
