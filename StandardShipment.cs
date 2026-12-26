using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_02
{
    internal class StandardShipment : Shipment
    {
        // StandardShipment inherits from Shipment.
        // No additional properties. Its constructor uses constructor chaining.

        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight:0.##} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee:0.##} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        }
    }
}