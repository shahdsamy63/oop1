using System;
using System.Collections.Generic;
using System.Text;

namespace OOP1
{
    internal class ExpressShipment:Shipment
    {
        private decimal extraFee;

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress? destination,decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination) {
            ExtraFee =extraFee;
        }

        public decimal ExtraFee
        {
            get{ return extraFee; }
            set{
                if (value >= 0) extraFee = value;
            }
        }
        public override decimal EstimatedCost
        {
            get { return (base.EstimatedCost + extraFee); }
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Shipment details >> trackingCode : {TrackingCode},description : {Description},weight : {Weight},deliveryFee : {DeliveryFee},Extra Fee : {ExtraFee},Estimated Cost : {EstimatedCost} ");
        }


    }
}
