namespace OOP1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Assignment 2 oop



            #region Part 01 : Theoretical Questions

            /*Q1 a >> Method Overloading is allow class to have same method name with different paramters (order,type,number).
                      Method Overriding allow derived class to do different implementation for a method in parent class.  */

            /*   b >> Static Binding is to determine which method to call (according to the refrence type) during compile time ,its faster and happens with method overloading,method hiding.
                      Dynamic Binding is to determine which method to call (according to the object) during run time ,its slower and happens with method overriding. */


            //Q2 a >> to prevent inheriting this class.
            //   b >> sealed class this class cant be inherited ,sealed method this method can be inherited but cant be overriden.
            //   c >> no because sealed keyword stops overriding.

            #endregion




            #region Part 02 : Practical

            Driver driver = new();
            driver.DriverId = 1;
            driver.FullName = "Ahmed Mohamed";
            driver.PhoneNumber = "2345678765";
            DeliveryCenter deliveryCenter = new();
            deliveryCenter.Driver = driver;
            Console.WriteLine($"Driver : {deliveryCenter.Driver.FullName}");
            Console.WriteLine("=============================================");


            DeliveryAddress d = new("cairo", "street12", 5);
            StandardShipment standard = new("101","mobile",2,100,d);
            ExpressShipment express = new("102","laptop",4,200,d,100);
            InternationalShipment international = new("103","ipad",3,300,d,"US",200);
            deliveryCenter.AddShipment(standard);
            deliveryCenter.AddShipment(express);
            deliveryCenter.AddShipment(international);
            deliveryCenter.PrintAllShipments();
            Console.WriteLine("=============================================");


            Console.WriteLine("Printing Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(standard);
            DeliveryHelper.PrintShipmentDetails(express);
            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine("=============================================");


            Shipment shipment = standard;
            Console.WriteLine($"Original Weight : {standard.Weight} KG");
            shipment.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            shipment.UpdateWeight(2, 10);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");
            Console.WriteLine("=============================================");

            Shipment[] shipments = { standard, express, international };
            foreach(Shipment s in shipments)
            {s.PrintShipment(); }
            Console.WriteLine("=============================================");


            //sealed class >>  we cant inherit from CompletedShipment class as its sealed.

            /*sealed method  >> child class cant override sealed method it will give compilation error and we should use method hiding to use it.
            //public override void GenerateCustomsReport()
            {
                base.GenerateCustomsReport();
            }

        public new void GenerateCustomsReport()
        {
            Console.WriteLine("hiding method");
        }
            */
            #endregion



            #endregion















    }

    }
}
