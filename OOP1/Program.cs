namespace OOP1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Part 1

            //Q1

            /* a  >>  struct is value type so when DeliveryAddress variable is copied into another variable it copies the value not the ref 
             * and any changes to the copied one will not affect the other.
             */

            /* b  >>  class is refrence type so when Customer variable is copied into another variable it copies the ref 
             * and any changes to the copied one will affect the other.
             */


            //Q2

            /* a  >>  no data hiding : all fields are public and can ba accessed or changed from anywhere.
             *   it has no properties to validate data and limit access to it.
             *   less flexibility 
            */

            /* b >>  it will restrict access to the data (only through get,set) ,validate it using properties and make it easy to maintain
             */


            #endregion


            #region Part 2


            // 1
            DeliveryAddress D1 = new DeliveryAddress("Cairo","Street12",6);
            DeliveryAddress D2 = D1;
            Console.WriteLine(D1.GetFullAddress());
            Console.WriteLine(D2.GetFullAddress());
            D2.SetBuildingNumber(4);
            Console.WriteLine(D1.GetFullAddress());
            Console.WriteLine(D2.GetFullAddress());


            // 2
            Shipment s1 = new Shipment("b65");
            Shipment s2 = new Shipment("vg2e","shipment desc",4,100,"destination11");

            s1.PrintShipment();
            s2.PrintShipment();
            s2.UpdateDeliveryFee(70);

            s2.UpdateDeliveryFee(0);
            s2.PrintShipment();
            Console.WriteLine(s1.EstimatedCost);


            #endregion




        }

    }
}
