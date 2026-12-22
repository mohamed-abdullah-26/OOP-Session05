using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session05.Smart_Delivery_Management_System
{
    internal class DeliveryCenter
    {
        private readonly Shipment[] shipments = new Shipment[50];
        private int count = 0;

        public string Name { get; set; }
        public Driver? Driver { get; set; }

        public DeliveryCenter(string name)
        {
            Name = name;
        }

        public void AddShipment(Shipment shipment)
        {
            if (shipment != null && count < shipments.Length)
            {
                shipments[count] = shipment;
                count++;
            }
        }

        public void PrintAllShipments()
        {
            Console.WriteLine($"Center: {Name}");
            if (Driver != null)
                Console.WriteLine($"Driver: {Driver.Name} ({Driver.Phone})");

            for (int i = 0; i < count; i++)
            {
                shipments[i].printShipmentDetails();
                Console.WriteLine("------------------------------------------");
            }
        }

        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i] is ITrackable trackable)
                    DeliveryReport.PrintShipment(trackable);
                else
                    Console.WriteLine(shipments[i].GetTrackingStatus());
            }
        }

    
    }
}
