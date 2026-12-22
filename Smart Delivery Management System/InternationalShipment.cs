using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session05.Smart_Delivery_Management_System
{
    internal class InternationalShipment :Shipment, ITrackable, IInsurable
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get => destinationCountry;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Destination country cannot be empty.");
                destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get => customsFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Customs fee cannot be negative.");
                customsFee = value;
            }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost()
        {
            return DeliveryFee + (Weight * 5m) + CustomsFee;
        }

        public override void printShipmentDetails()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost()} EGP");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report - Tracking: {TrackingCode} | Country: {DestinationCountry} | Fee: {CustomsFee} EGP");
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is {TrackingStatus}.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost() * 0.12m;
        }
    }
}
