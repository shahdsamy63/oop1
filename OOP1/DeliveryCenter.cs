using System;
using System.Collections.Generic;
using System.Text;

namespace OOP1
{
    public class DeliveryCenter
    {
         private Shipment[]shipments;
        private string centerName;

        public DeliveryCenter(){ shipments = new Shipment[20]; }

        public Shipment this[int index]
        {
            get {
                if (index > 9 || index < 0)
                    return new Shipment("00");
                return shipments[index]; }
            set
            {
                if (index > 9 || index < 0) return;
                    shipments[index] = value; }
        }

        public Shipment this[string trackCode]
        {
            get
            {
                foreach(Shipment shipment in shipments)
                {
                    if (shipment!=null && shipment.TrackingCode == trackCode)
                        return shipment;
                }
                return new Shipment("00");
            }

        }

        public string CenterName
        {
            get{return centerName;}
            set {if(!string.IsNullOrWhiteSpace(value)) centerName = value; }

        }
        public string AddShipment(Shipment shipment)
        {
            for (int i=0; i<shipments.Length;++i)
            {
                if (shipments[i] == null)
                   { shipments[i] = shipment;
                    return "shipment added successfully";
                }


            }
            return "center is full";

        }

        public string RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; ++i)
            {
                if (shipments[i]!= null&& shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return "shipment removed successfully";
                }


            }
            return "shipment not found";

        }



        public void PrintAllShipments()
        {

            foreach (Shipment shipment in shipments)
            {
                if (shipment!= null )
                  shipment.PrintShipment();
            }

        }





    }
}
