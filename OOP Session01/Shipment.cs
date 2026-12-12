using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session01
{
    internal struct Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        public DeliveryAddress Destination { get; set; }

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
                else throw new ArgumentException("Tracking code cannot be null or empty.");
            }
        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
                else throw new ArgumentException("Description cannot be null or empty.");
            }
        }
        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
                else throw new ArgumentException("Weight must be a positive value.");
            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
                else throw new ArgumentException("Delivery fee cannot be negative.");
            }
        }
        public decimal EstimatedCost
        {
            get { return (weight * 5m) + deliveryFee; }
        }
        public Shipment(string tracingCode)
        {
            if (string.IsNullOrWhiteSpace(tracingCode))
            {
                throw new ArgumentException("Tracking code cannot be null or empty.");
            }
            TrackingCode = tracingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress();
        }
        public Shipment(string trackingCode, string description, decimal weight,

            decimal deliveryFee, DeliveryAddress? destination) : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination ?? new DeliveryAddress();
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }
        public void printShipment()
        {
            {
                Console.WriteLine($"Tracking Code: {TrackingCode}\nDescription: {Description}\nWeight: {Weight}\nDelivery Fee: {DeliveryFee}\nEstimated Cost: {EstimatedCost}\nDestination: {Destination.GetFullAddress}");
            }

        }
    }
}
