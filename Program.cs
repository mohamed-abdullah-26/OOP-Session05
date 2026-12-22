using OOP_Session05.Smart_Delivery_Management_System;

namespace OOP_Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryUtilities.PrintSystemTitle();
     DeliveryUtilities.PrintSeparator();

        Driver driver = new Driver(101, "Ahmed Mohamed", "01012345678");


            DeliveryCenter center = new DeliveryCenter("Cairo Central Hub");
            center.Driver = driver;

       DeliveryAddress standardAddress = new DeliveryAddress("Cairo", "Nasr City", 15);



            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3m, 80m, standardAddress);



            DeliveryAddress expressAddress = new DeliveryAddress("Giza", "Dokki", 22);


     ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, expressAddress, 30m);

            DeliveryAddress intlAddress = new DeliveryAddress("Berlin", "Mitte", 10);



      InternationalShipment international = new InternationalShipment("SH003", "Television", 8m, 120m, intlAddress, "Germany", 100m);

            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");


            DeliveryUtilities.PrintSeparator();



            Shipment assignedShipment = standard;
            Console.WriteLine($"Original Shipment : {standard.TrackingCode}");



       Console.WriteLine($"Assigned Shipment : {assignedShipment.TrackingCode}");

            Console.WriteLine($"Same Object: {ReferenceEquals(standard, assignedShipment)}");

     DeliveryUtilities.PrintSeparator();

            Shipment shallowCopy = standard.ShallowCopy();

         Console.WriteLine($"Original Shipment Address: {standard.Destination.City}");

            Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.City}");


            Console.WriteLine("Changing copied shipment address...");

      shallowCopy.Destination.City = "Giza";



      Console.WriteLine($"Original Shipment Address: {standard.Destination.City}");


            Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.City}");

       Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(standard.Destination, shallowCopy.Destination)}");
            standard.Destination.City = "Cairo";

            DeliveryUtilities.PrintSeparator();

     Shipment deepCopy = standard.DeepCopy();

            Console.WriteLine($"Original Shipment Address: {standard.Destination.City}");


            Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.City}");

       Console.WriteLine("Changing copied shipment address...");

            deepCopy.Destination.City = "Giza";


            Console.WriteLine($"Original Shipment Address: {standard.Destination.City}");

            Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.City}");

            Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(standard.Destination, deepCopy.Destination)}");
            DeliveryUtilities.PrintSeparator();


            standard.UpdateTrackingStatus("Ready");


            express.UpdateTrackingStatus("Out for Delivery");

            international.UpdateTrackingStatus("Delivered");



       Console.WriteLine(standard.GetSummary());

            Console.WriteLine(express.GetSummary());

      Console.WriteLine(international.GetSummary());


       Console.WriteLine($"{standard.TrackingCode} Is Delivered: {standard.IsDelivered()}");


   Console.WriteLine($"{international.TrackingCode} Is Delivered: {international.IsDelivered()}");
      DeliveryUtilities.PrintSeparator();


        center.AddShipment(standard);

           center.AddShipment(express);

         center.AddShipment(international);

            center.PrintAllShipments();

        center.PrintTrackingStatuses();

            DeliveryReport.PrintInsurance(standard);

        DeliveryReport.PrintInsurance(express);

            DeliveryReport.PrintInsurance(international);

            ITrackable[] trackables = { standard, express, international };

            foreach (ITrackable item in trackables)


                DeliveryReport.PrintShipment(item);

            IInsurable[] insurables = { standard, express, international };

          
      foreach (IInsurable item in insurables)

                DeliveryReport.PrintInsurance(item);


    DeliveryUtilities.PrintSeparator();

            standard.UpdateWeight(5m);
            standard.UpdateWeight(5m, 0.5m);


        DeliveryAddress priorityAddress = new DeliveryAddress("Munich", "Schwabing", 8);

            PriorityInternationalShipment priorityShipment = new PriorityInternationalShipment(
                "SH004", "Medical Device", 4m, 150m, priorityAddress, "Germany", 120m);



       priorityShipment.GenerateCustomsReport();

            CompletedShipment completedShipment = new CompletedShipment(
                "SH005", "Books", 1.5m, 50m, standardAddress);


   completedShipment.printShipmentDetails();


            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            Console.WriteLine("Assignment Completed");
           
        }
    }
}
