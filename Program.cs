using oop_session02.Delivery;
using oop_session02.Shipments;

namespace oop_session02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question1
            //a) What is the difference between a class and a struct?
            // ..struct placed in stack stores the actual value ,does not allow inheritance 
            // ..class placed in heap and the box carries the address to this reference ,stores a  reference for the value , allows inheritance.
            //<-------------------------------------------------------------------------------->

            //b) Why are classes more suitable than structs for large applications?
            // because it allows inheritance => code reusablity
            // it is reference type => sharing objects without coping the data every time.



            #endregion

            #region question2
            // a) Which class is the parent class?
            // Shipment

            //----------->
            //b) Which class is the child class?
            // ExpressShipment

            //----------->
            //c) What members are inherited by ExpressShipment?
            //The TrackingCode property

            //----------->
            //d) Why is inheritance better than duplicating the same code in multiple classes?
            // increase Code Reusablity.
            // easy to maintain the code.






            #endregion

            #region main
            //1. Create a DeliveryCenter.
              Console.Write("Entre Delivery Center Name : ");
              string centerName = Console.ReadLine() ?? "Unknown";
              DeliveryCenter deliveryCenter = new DeliveryCenter(centerName);
            //2.1 Standard
            #region Standard
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine(" Standard Shipment ---");

            Console.Write("Tracking Code: ");
            string trackingStandard = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string descriptionStandard = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal.TryParse(Console.ReadLine(), out decimal weightStandard);

            Console.Write("Delivery Fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal feeStandard);

            Console.Write("City: ");
            string cityStandard = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string streetStandard = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int.TryParse(Console.ReadLine(), out int buildingStandard);

            DeliveryAddress addressStandard =
                new DeliveryAddress(cityStandard, streetStandard, buildingStandard);

            StandardShipment standard = new StandardShipment(
                trackingStandard, descriptionStandard, weightStandard, feeStandard, addressStandard
            );
            #endregion

            //2.2 Express

            #region Express
            Console.WriteLine("\n------------------------------------------------");
            Console.WriteLine("\n--- Express Shipment");

            Console.Write("Tracking Code: ");
            string trackingExpress = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string descriptionExpress = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal.TryParse(Console.ReadLine(), out decimal weightExpress);

            Console.Write("Delivery Fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal feeExpress);

            Console.Write("City: ");
            string cityExpress = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string streetExpress = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int.TryParse(Console.ReadLine(), out int buildingExpress);

            Console.Write("Extra Fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal extraFeeExpress);

            DeliveryAddress addressExpress =
                new DeliveryAddress(cityExpress, streetExpress, buildingExpress);

            ExpressShipment express = new ExpressShipment(
                trackingExpress, descriptionExpress, weightExpress, feeExpress,
                addressExpress, extraFeeExpress
            );
            #endregion

            //2.3international
            #region International
            Console.WriteLine("\n-------------------------------------------------------------");
            Console.WriteLine("International Shipment ---");

            Console.Write("Tracking Code: ");
            string trackingInternational = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string descriptionInternational = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal.TryParse(Console.ReadLine(), out decimal weightInternational);

            Console.Write("Delivery Fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal feeInternational);

            Console.Write("City: ");
            string cityInternational = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string streetInternational = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int.TryParse(Console.ReadLine(), out int buildingInternational);

            Console.Write("Destination Country: ");
            string countryInternational = Console.ReadLine() ?? "";

            Console.Write("Customs Fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal customsFeeInternational);

            DeliveryAddress addressInternational =
                new DeliveryAddress(cityInternational, streetInternational, buildingInternational);

            InternationalShipment international =
                new InternationalShipment(
                    trackingInternational, descriptionInternational, weightInternational, feeInternational,
                    addressInternational, countryInternational, customsFeeInternational
                );


            #endregion

            // 8  Add the shipments to the delivery center.
            deliveryCenter.AddShipment(standard);
            deliveryCenter.AddShipment(express);
            deliveryCenter.AddShipment(international);

            Console.WriteLine("\n--- All Shipments ---");

            for (int i = 0; i < 3; i++)
            {
                if (deliveryCenter[i] != null)
                    deliveryCenter[i].PrintShipment();
            }

            //9.Search for a shipment using the existing tracking code indexer.


            Console.Write("\nEnter Tracking Code to Search: ");
            string Code = Console.ReadLine() ?? "";

            Shipment found = deliveryCenter[Code];

            if (found != null)
                found.PrintShipment();
            else
                Console.WriteLine("Shipment not found.");
            Console.WriteLine("===============================================================");

            //10. Remove one shipment using its tracking code.
            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine() ?? "";

            if (deliveryCenter.RemoveShipment(removeCode))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment not found.");
            Console.WriteLine("================================================================");

            //11. Print the remaining shipments.
            Console.WriteLine("--------Remaining Shipments-----------");
            Console.WriteLine("=======================================");
            deliveryCenter.PrintAllShipments();



            #endregion
        }
    }
}
