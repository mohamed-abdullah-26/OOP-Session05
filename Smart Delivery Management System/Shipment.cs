using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session05.Smart_Delivery_Management_System
{
    internal abstract partial class Shipment
    {
        public static int TotalShipmentsCreated;

        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        public string TrackingCode
        {
            get => trackingCode;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code cannot be empty.");
                trackingCode = value;
            }
        }

        public string Description
        {
            get => description;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be empty.");
                description = value;
            }
        }

        public decimal Weight
        {
            get => weight;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than zero.");
                weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => deliveryFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Delivery fee cannot be negative.");
                deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        protected Shipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            TrackingStatus = "In Transit";
            TotalShipmentsCreated++;
        }

        public abstract decimal EstimatedCost();
        public abstract void printShipmentDetails();

        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            Weight = newWeight + packingWeight;
        }

        public Shipment CopyShipment()
        {
            return DeepCopy();
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            if (Destination != null)
            {
                copy.Destination = new DeliveryAddress(
                    Destination.City, Destination.Street, Destination.BuildingNumber);
            }
            return copy;
        }
    }
}
