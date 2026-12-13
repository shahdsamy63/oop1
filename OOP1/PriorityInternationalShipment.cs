using System;
using System.Collections.Generic;
using System.Text;

namespace OOP1
{
    internal class PriorityInternationalShipment:InternationalShipment
    {
       public PriorityInternationalShipment( string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress? destination, string destinationCountry, decimal customFee) : base(trackingCode, description, weight, deliveryFee, destination,destinationCountry,customFee)
        {
           
        }

        public sealed override void GenerateCustomsReport()
        {
            base.GenerateCustomsReport();
        }
    }
}
