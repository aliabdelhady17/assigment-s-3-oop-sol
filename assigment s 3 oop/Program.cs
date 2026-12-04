using System.Numerics;
using System.Text;
using System.Timers;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace assigment_s_3_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1

            // a)
            //Method Overloading: Defining multiple methods in the same class with the same name but different parameters(number, type, or order). It achieves Compile - Time Polymorphism.

            //Method Overriding: Redefining a base class (virtual) method in a derived class using the override keyword with the exact same signature(name and parameters) to provide a specific implementation.It achieves Run-Time Polymorphism.

            // b)
            // Static Binding(Early Binding): The method call is resolved by the compiler at compile time based on the reference type.

            //Dynamic Binding(Late Binding): The method call is resolved at run time based on the actual object type in memory.
            #endregion


            #region Q2
            //a) Purpose of the sealed keyword on a class:

            //It prevents other classes from inheriting from that class (stops the inheritance chain) .


            // b) Difference between a sealed class and a sealed method:

            //Sealed Class: Cannot be inherited by any other class at all.

            //Sealed Method: Exists inside an inheritable derived class; it allows the class itself to be inherited, but prevents further derived classes from overriding that specific method again.

            // c) Can a sealed method be overridden? Why?
            // No. Because sealed blocks any further subclass from overriding that method's behavior.
            #endregion


            #region Q10
            // a. Create a Driver
            Driver driver = new Driver(101, "Ahmed Mohamed", "01012345678");

            // b. Create a DeliveryCenter
            DeliveryCenter center = new DeliveryCenter("Kafr El-Sheikh Hub");

            // c. Assign the Driver to the DeliveryCenter
            center.Driver = driver;

            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            Console.WriteLine($"Driver : {center.Driver.FullName}");
            Console.WriteLine("------------------------------------------");

            DeliveryAddress addr1 = new DeliveryAddress("Kafr El-Sheikh", "Main St", 10);
            DeliveryAddress addr2 = new DeliveryAddress("Cairo", "Nile St", 25);
            DeliveryAddress addr3 = new DeliveryAddress("Berlin", "Berlin Rd", 5);

            // d. Create one StandardShipment
            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3m, 80m, addr1);

            // e. Create one ExpressShipment
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, addr2, 30m);

            // f. Create one InternationalShipment
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8m, 120m, addr3, 100m, "Germany");

            // g. Add all shipments to the DeliveryCenter
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // h. Print all shipments using PrintAllShipments()
            center.PrintAllShipments();

            // i. Call DeliveryHelper.PrintShipmentDetails() for each shipment
            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine("Standard Shipment Printed Successfully.");
            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine("Express Shipment Printed Successfully.");
            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine("International Shipment Printed Successfully.");

            // j. Demonstrate both versions of UpdateWeight()
            Console.WriteLine("==========================================");
            Console.WriteLine("Updating Weight...");
            Console.WriteLine($"Original Weight : {standard.Weight} KG");
            standard.UpdateWeight(5m);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            standard.UpdateWeight(5m, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");

            // k. Build a Shipment[] holding mixed types and print all of them in a loop
            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using Shipment[]...");
            Shipment[] mixedShipments = new Shipment[] { standard, express, international };
            foreach (Shipment s in mixedShipments)
            {
                s.PrintShipment();
                Console.WriteLine("------------------------------------------");
            }

            // l. Demonstrate the sealed class and sealed method
            CompletedShipment completed = new CompletedShipment("SH004", "Books", 4m, 50m, addr1);
            PriorityInternationalShipment priorityIntl = new PriorityInternationalShipment("SH005", "Medical Kit", 6m, 150m, addr3, "Germany", 120m);
            priorityIntl.GenerateCustomsReport();

            // Note: A class cannot inherit from CompletedShipment because it is marked 'sealed'.
            // Note: GenerateCustomsReport() is sealed in PriorityInternationalShipment so further subclasses cannot override it again.
            #endregion
        }
    }
}
