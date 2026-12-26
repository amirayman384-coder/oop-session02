using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_02
{
    internal class Shipment
    {
        // 1. Shipment Class
        // Reuse Shipment from Assignment 01 (now a class).
        // Properties: TrackingCode, Description, Weight, DeliveryFee, Destination
        // Keep: validation rules, constructor overloading, EstimatedCost,
        //       UpdateDeliveryFee(), PrintShipment()

        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        public string TrackingCode
        {
            get => _trackingCode;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code cannot be empty.");
                _trackingCode = value;
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be empty.");
                _description = value;
            }
        }

        public decimal Weight
        {
            get => _weight;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than zero.");
                _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Delivery fee cannot be negative.");
                _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        // Constructor Overloading
        public Shipment(string trackingCode, string description, decimal weight,
                        decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        // Overload: takes city and street directly (constructor chaining)
        public Shipment(string trackingCode, string description, decimal weight,
                        decimal deliveryFee, string city, string street)
            : this(trackingCode, description, weight, deliveryFee, new DeliveryAddress(city, street))
        {
        }

        // DeliveryFee + (Weight * 5)
        public virtual decimal EstimatedCost => DeliveryFee + Weight * 5;

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;   // validation is applied by the property
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine("Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight:0.##} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee:0.##} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        }
    }
}