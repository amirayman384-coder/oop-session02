using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_02
{
    internal class DeliveryCenter
    {
        // 3. DeliveryCenter Class
        // Members: CenterName (string), Shipments (Shipment[], private, up to 20).
        // Keep: indexers and AddShipment() from Assignment 01.
        // Add:  RemoveShipment(), PrintAllShipments()

        private const int MaxShipments = 20;

        private readonly Shipment[] _shipments = new Shipment[MaxShipments];
        private int _count;

        private string _centerName;

        public string CenterName
        {
            get => _centerName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Center name cannot be empty.");
                _centerName = value;
            }
        }

        public int Count => _count;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        // Indexer by position
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new IndexOutOfRangeException("Invalid shipment index.");
                return _shipments[index];
            }
        }

        // Indexer by tracking code (returns null if not found)
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _count; i++)
                {
                    if (_shipments[i].TrackingCode == trackingCode)
                        return _shipments[i];
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                throw new ArgumentNullException(nameof(shipment));

            if (_count >= MaxShipments)
            {
                Console.WriteLine("Delivery center is full.");
                return false;
            }

            _shipments[_count++] = shipment;
            Console.WriteLine("Shipment Added Successfully.");
            return true;
        }

        // RemoveShipment: searches by tracking code.
        // Found -> remove it and return true. Otherwise -> return false.
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < _count - 1; j++)
                        _shipments[j] = _shipments[j + 1];

                    _shipments[--_count] = null;
                    return true;
                }
            }
            return false;
        }

        // Prints only the shipments (no header)
        public void PrintShipments()
        {
            for (int i = 0; i < _count; i++)
            {
                _shipments[i].PrintShipment();
                Console.WriteLine();
                Console.WriteLine("------------------------------------------");
                Console.WriteLine();
            }
        }

        // void PrintAllShipments(): print all stored shipments
        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine($"Delivery Center : {CenterName}");
            Console.WriteLine("==========================================");
            PrintShipments();
        }
    }
}