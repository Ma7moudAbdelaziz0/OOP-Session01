using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session01
{
    internal class Shipment
    {

        #region Attributes
        private string trackingCode;
        private string description;
        private double weight;
        private double deliveryFee;
        #endregion

        #region Properties
        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }
        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }
        public double DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }
        public double EstimatedCost { get { return DeliveryFee + (weight * 5); } }

        #endregion

        #region Constructors

        public Shipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Tracking code cannot be null or whitespace");

            TrackingCode = trackingCode;
            Description = "Unknown";
            weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress();
        }

        public Shipment(string trackingCode, string description, double weight, double deliveryFee, DeliveryAddress? destination) : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination ?? new DeliveryAddress();
        }
        #endregion

        #region Methods

        public bool UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = (double)newFee;
                return true;
            }
            return false;
        }

        public string PrintShipmentDetails()
        {
            return $"Tracking Code: {TrackingCode}\nDescription: {Description}\nWeight: {Weight}\nDelivery Fee: {DeliveryFee}\nEstimated Cost: {EstimatedCost}\nDestination: {Destination.GetFullAddress()}";
        }

        #endregion
    }

}
