using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session01
{
    internal struct Shipment
    {
        private int _TrackingCode;
        private string _Description;
        private int _Weight;
        private decimal _DeliveryFee;
         
        public int getTrackingCode() { return _TrackingCode; }
        public string Description
        {
            get {  return _Description; }
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Description cannot be null or empty.");
                }
                _Description = value;
            }
        }
        public int Weight
        {
            get { return _Weight; }
            set
            {
                if(value <= 0)
                {
                    throw new ArgumentException("Weight must be a positive value.");
                }
                _Weight = value;
            }
        }
        public decimal DeliveryFee
        {
            get { return _DeliveryFee; }
            private set
            {
                if(value < 0)
                {
                    throw new ArgumentException("Delivery fee cannot be negative.");
                }
                _DeliveryFee = value;
            }
        }
        public  string Destination { get; set; }
         
        public Shipment(int trackingCode, string description, int weight, decimal deliveryFee, string destination)
        {
            if (trackingCode <= 0)
            {
                throw new ArgumentException("Tracking code must be a positive value.");
            }
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Description cannot be null or empty.");
            }
            if (weight <= 0)
            {
                throw new ArgumentException("Weight must be a positive value.");
            }
            if (deliveryFee < 0)
            {
                throw new ArgumentException("Delivery fee cannot be negative.");
            }
            if (string.IsNullOrWhiteSpace(destination))
            {
                throw new ArgumentException("Destination cannot be null or empty.");
            }
            _TrackingCode = trackingCode;
            _Description = description;
            _Weight = weight;
            _DeliveryFee = deliveryFee;
            Destination = destination;
        }
        public decimal EstimatedCost()
            {
            
            return DeliveryFee+((decimal)Weight * 5m);
        }


    }
}