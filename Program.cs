namespace OOP_02
{
    internal class Program
    {
        static string ReadText(string message)
        {
            Console.WriteLine(message);
            return Console.ReadLine() ?? "";
        }

        static decimal ReadDecimal(string message)
        {
            Console.WriteLine(message);
            return decimal.Parse(Console.ReadLine() ?? "0");
        }

        static DeliveryAddress ReadAddress()
        {
            string city = ReadText("City:");
            string street = ReadText("Street:");
            return new DeliveryAddress(city, street);
        }

        static void Main(string[] args)
        {
            /*
             * OOP 02 - Smart Delivery Management System
             *
             * ================= Part 01 : Theoretical Questions =================
             *
             * Question 1
             * a) What is the difference between a class and a struct?
             *    Answer: A class is a reference type (stored on the heap, copying it copies
             *            the reference) and supports inheritance. A struct is a value type
             *            (copied by value, usually on the stack) and can't inherit from
             *            another class or struct (it can implement interfaces).
             *
             * b) Why are classes more suitable than structs for large applications?
             *    Answer: Classes support inheritance and polymorphism, so code can be reused
             *            and extended. They are passed by reference, so large objects are not
             *            copied again and again, and they can be shared and changed safely.
             *
             * Question 2   (Shipment / ExpressShipment : Shipment)
             * a) Which class is the parent class?
             *    Answer: Shipment.
             *
             * b) Which class is the child class?
             *    Answer: ExpressShipment.
             *
             * c) What members are inherited by ExpressShipment?
             *    Answer: The accessible members of Shipment, here the TrackingCode property.
             *            (Constructors are not inherited, and private members can't be accessed.)
             *
             * d) Why is inheritance better than duplicating the same code in multiple classes?
             *    Answer: It avoids code duplication, makes maintenance easier (a fix in the
             *            parent applies to all children), and keeps the design consistent.
             */

            // ================= Part 02 : Practical =================

            // 1. Create a DeliveryCenter + 2. Read the center name from the user
            Console.WriteLine("Enter Delivery Center Name:");
            DeliveryCenter center = new DeliveryCenter(Console.ReadLine() ?? "");
            Console.WriteLine();

            // 3 + 6. Create one StandardShipment (data from the user)
            Console.WriteLine("--- Standard Shipment ---");
            StandardShipment standard = new StandardShipment(
                ReadText("Tracking Code:"),
                ReadText("Description:"),
                ReadDecimal("Weight:"),
                ReadDecimal("Delivery Fee:"),
                ReadAddress());
            Console.WriteLine();

            // 4 + 6. Create one ExpressShipment (data from the user)
            Console.WriteLine("--- Express Shipment ---");
            ExpressShipment express = new ExpressShipment(
                ReadText("Tracking Code:"),
                ReadText("Description:"),
                ReadDecimal("Weight:"),
                ReadDecimal("Delivery Fee:"),
                ReadAddress(),
                ReadDecimal("Extra Fee:"));
            Console.WriteLine();

            // 5 + 6. Create one InternationalShipment (data from the user)
            Console.WriteLine("--- International Shipment ---");
            InternationalShipment international = new InternationalShipment(
                ReadText("Tracking Code:"),
                ReadText("Description:"),
                ReadDecimal("Weight:"),
                ReadDecimal("Delivery Fee:"),
                ReadAddress(),
                ReadText("Destination Country:"),
                ReadDecimal("Customs Fee:"));
            Console.WriteLine();

            // 7. Add the shipments to the delivery center
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);
            Console.WriteLine();

            // 8. Print all shipments
            center.PrintAllShipments();

            // 9. Search for a shipment using the tracking code indexer
            Console.WriteLine("Enter Tracking Code to Search:");
            string searchCode = Console.ReadLine() ?? "";
            Shipment found = center[searchCode];
            Console.WriteLine();
            if (found != null)
                found.PrintShipment();
            else
                Console.WriteLine("Shipment Not Found.");
            Console.WriteLine();

            // 10. Remove one shipment using its tracking code
            Console.WriteLine("Enter Tracking Code to Remove:");
            string removeCode = Console.ReadLine() ?? "";
            Console.WriteLine();
            if (center.RemoveShipment(removeCode))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment Not Found.");
            Console.WriteLine();

            // 11. Print the remaining shipments
            Console.WriteLine("==========================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("==========================================");
            center.PrintShipments();
        }
    }
}