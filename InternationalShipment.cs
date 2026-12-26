using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_02
{
    internal class InternationalShipment : Shipment
    {
        // InternationalShipment inherits from Shipment.
        // DestinationCountry cannot be null, empty, or whitespace.
        // CustomsFee must be >= 0.
        // EstimatedCost = DeliveryFee + (Weight * 5) + CustomsFee

        private string _destinationCountry;
        private decimal _customsFee;

        public string DestinationCountry
        {
            get => _destinationCountry;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Destination country cannot be empty.");
                _destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get => _customsFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Customs fee cannot be negative.");
                _customsFee = value;
            }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight,
                                     decimal deliveryFee, DeliveryAddress destination,
                                     string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Description         : {Description}");
            Console.WriteLine($"Weight              : {Weight:0.##} KG");
            Console.WriteLine($"Delivery Fee        : {DeliveryFee:0.##} EGP");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee:0.##} EGP");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost:0.##} EGP");
        }
    }
}