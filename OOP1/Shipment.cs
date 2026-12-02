using System;
using System.Collections.Generic;
using System.Text;

namespace OOP1
{
    internal struct Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        private string destination;
        public string Destination {
             get { return destination; }
             set
            {
                destination = value;
            }
        }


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

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if(value > 0)
                weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }


        public decimal EstimatedCost
        {
            get { return (deliveryFee+(weight*5)); }
        }

        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            destination = "def destination";


        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee,string destinationn)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            destination = destinationn;

        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0) DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine($"Shipment details >> trackingCode is {trackingCode},description is {description},weight is {weight},deliveryFee is {deliveryFee},destination is {destination} ");
        }


    }
}
