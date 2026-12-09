namespace OOP1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Assignment 2 oop



            #region Part 01 : Theoretical Questions

            //Q1 a >> class is refrence type and can be inherited and struct is value type and cant be inherited.
            //   b >> because classes allow inheritance.

            //Q2 a >> shipment.
            //   b >> ExpressShipment.
            //   c >> trackingCode property.
            //   d >> because its better for code reusabilty and maintainance.

            #endregion


            #region Part 02 : Practical

            DeliveryCenter dc = new();

            Console.WriteLine("enter center name");
            dc.CenterName = Console.ReadLine();



            string trackingCode, description, city, street;
            decimal weight, deliveryFee;
            int buildingNumber;

            DeliveryAddress da;


            //7
            for(int i = 0; i < 3; ++i)
            {
                if(i == 0) Console.WriteLine("Standard Shipment Data >>>");
                if (i == 1) Console.WriteLine("Express Shipment Data >>>");
                if (i == 2) Console.WriteLine("International Shipment Data >>>");

                Console.Clear();
                Console.WriteLine("enter tracking code");
                trackingCode = Console.ReadLine();

                Console.WriteLine("enter description");
                description = Console.ReadLine();

                Console.WriteLine("enter weight");
                weight = decimal.Parse(Console.ReadLine());

                Console.WriteLine("enter delivery fee");
                deliveryFee = decimal.Parse(Console.ReadLine());

                Console.WriteLine("enter city");
                city = Console.ReadLine();

                Console.WriteLine("enter street");
                street = Console.ReadLine();

                Console.WriteLine("enter buildingNumber");
                buildingNumber = int.Parse(Console.ReadLine());

                da = new DeliveryAddress(city, street, buildingNumber);

                if (i == 0) 
                {StandardShipment standard = new StandardShipment(trackingCode, description, weight, deliveryFee, da);
                    dc.AddShipment(standard);
                }
                if (i == 1) 
                {ExpressShipment express = new ExpressShipment(trackingCode, description, weight, deliveryFee, da, 100);
                    dc.AddShipment(express);
                    Console.WriteLine(express.EstimatedCost);
                }
                if (i == 2) {InternationalShipment international = new InternationalShipment(trackingCode, description, weight, deliveryFee, da, "US", 200);
                    dc.AddShipment(international);
                    Console.WriteLine(international.EstimatedCost);

                }

            }



            //8
            dc.PrintAllShipments();

            //9
            Console.WriteLine("enter tracking code to search");
            Shipment trackcode = dc[Console.ReadLine()];
           trackcode.PrintShipment();
            
            // 10
            Console.WriteLine("Enter Tracking Code to Remove:");
            Console.WriteLine(dc.RemoveShipment(Console.ReadLine()));

            //11
            Console.WriteLine("remaining shipments:");
            dc.PrintAllShipments();
            
            #endregion



            #endregion










            #region  DeliveryCenter 

            //DeliveryCenter d = new();

            //for(int i = 1; i<=1; ++i)
            //{
            //    Console.WriteLine("enter shipment 1 data");

            //    Console.WriteLine("enter tracking code");
            //    string trackingCode = Console.ReadLine();

            //    Console.WriteLine("enter description");
            //    string description = Console.ReadLine();

            //    Console.WriteLine("enter weight");
            //    decimal weight = decimal.Parse(Console.ReadLine());

            //    Console.WriteLine("enter delivery fee");
            //    decimal deliveryFee =decimal.Parse( Console.ReadLine()); 

            //    Console.WriteLine("enter city");
            //    string city = Console.ReadLine();

            //    Console.WriteLine("enter street");
            //    string street = Console.ReadLine();

            //    Console.WriteLine("enter buildingNumber");
            //    int buildingNumber = int.Parse(Console.ReadLine());

            //    DeliveryAddress da = new DeliveryAddress(city,street,buildingNumber);
            //    Shipment s = new Shipment(trackingCode, description, weight, deliveryFee,da );
            //    d.AddShipment(s);

            //}




            //for (int i = 0; i <1 ; ++i)
            //{
            //    if (d[i].TrackingCode != null)
            //    {

            //        d[i].PrintShipment();

            //    }
            //}


            //Console.WriteLine("enter tracking code");
            //string trackcode = Console.ReadLine();
            //for (int i = 0; i < 1; ++i)
            //{
            //    if (d[i].TrackingCode ==  trackcode)
            //    {

            //        d[i].PrintShipment();

            //    }

            //}


            #endregion







        }

    }
}
