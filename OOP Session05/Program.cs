using System.Net;
using System.Runtime.Intrinsics.X86;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OOP_Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1

            ////What happens when you assign one object variable to another object variable?

            //Both variables refer to the same object in memory

            ////  b) Does assigning one object to another create a new object? Explain.

            // No, assigning an object variable to another object variable does not create a new object.Both variables refer to the same object in memory


            //// c) What is the difference between copying an object and copying its reference?

            //Copying an object creates a new object, while copying a reference makes two variables refer to the same object in memory
            #endregion

            #region Question2

            //a) What is a Shallow Copy?
            //  Shallow Copy creates a new object and copies all fields. Value types are copied by value, while reference types share the same referenced objects

            // // b) What is a Deep Copy?

            //  Deep Copy creates a new object and independent copies of all nested objects

            //  //c) What happens to reference-type members when a Shallow Copy is created?

            //  Shallow Copy creates a new object, but both objects share the same nested objects

            ////d) What happens to reference-type members when a Deep Copy is created?


            //  It creates a new object and new independent nested objects. Changes made to the copy do not affect the original object

            //  //e) Give one situation where Deep Copy would be safer than Shallow Copy.

            //  I have a Customer object that contains:
            //   Name
            //   Address
            //   Balance
            //  I want to create a copy of the customer and modify its data without affecting the original customer

            //  Therefore => you should use Deep Copy

            #endregion


            #region Question3

            // a) What is a static field, and how is it different from an instance field ?

            //   Static Field: Belongs to the class, and one copy is shared among all objects
            //   Instance Field: Belongs to each object, and each object has its own separate copy

            //   //b) What is a static method? Can a static method directly access instance members?


            //   Static members belong to the class not to any instance
            //   static method cannot directly access instance members

            //   //c) What is a static constructor, and when is it executed?

            //   A Static Constructor is a special constructor declared using the static keyword It is executed only once, automatically, before the class is used for the first time
            //  // d) What is a static class? Can you create an object from a static class?
            //a static class is a class declared using the static keyword.You cannot create an object from a static class
            #endregion


            #region Question4

            //a) What is an Extension Method?

            //   add a new method to an existing type without modifying the original type or creating a new derived type

            //  //b) What keyword must be used in the first parameter of an extension method?


            //  The first parameter must use the this

            ////  c) Where must an extension method be declared?

            //  extension method must be declared inside a static class.

            //  //Can not an exception method access private members of the class?

            //  An extension method cannot access private members of the class.
            #endregion

            #region Quesyion5

            //a) What is a Partial Class?


            //  Partial Class allows to split the definition of one class into multiple parts.
            //  Each part can be in a different file.During compilation, the compiler combines all parts and treats them as one class
            //  #endregion


            //  //b) Why would a developer split one class into multiple files?

            //  To organize large classes across multiple files, separate generated code from custom code, and improve maintainability and readability

            ////c) What is a Partial Method?

            //  A Partial Method is a method declaration without an implementation in one part of a partial class. It can be optionally implemented in another part of the same partial class

            // //d) What happens if a declared partial method has no implementation?


            // The compiler removes the method declaration and all its calls during compilation, and no compilation error occurs.

            #endregion

            #region Question6



            DeliveryUtilities.PrintSystemTitle();
            DeliveryUtilities.PrintSeparator();



            DeliveryCenter center = new DeliveryCenter();

            center.CenterName = ReadRequiredText("Enter Center Name: ");


            Driver driver = new Driver();

            driver.DriverId = (int)ReadPositiveDecimal("Enter Driver ID: ");

            driver.FullName = ReadRequiredText("Enter Driver Full Name: ");

            driver.PhoneNumber = ReadRequiredText("Enter Driver Phone Number: ");

            center.Driver = driver;

            Console.WriteLine("\n Standard Shipment ");

            ReadCommonShipmentData(
                out string code1,
                out string desc1,
                out decimal weight1,
                out decimal fee1,
                out DeliveryAddress address1);

            StandardShipment standard = new StandardShipment(
                code1, desc1, weight1, fee1, address1);

            Console.WriteLine("\nExpress Shipment");

            ReadCommonShipmentData(
                out string code2,
                out string desc2,
                out decimal weight2,
                out decimal fee2,
                out DeliveryAddress address2);

            decimal extraFee = ReadNonNegativeDecimal("Enter Extra Fee: ");

            ExpressShipment express = new ExpressShipment(
                code2, desc2, weight2, fee2, address2, extraFee);

            Console.WriteLine("\nInternational Shipment ");

            ReadCommonShipmentData(
                out string code3,
                out string desc3,
                out decimal weight3,
                out decimal fee3,
                out DeliveryAddress address3);

            string country = ReadRequiredText("Enter Destination Country: ");

            decimal customsFee = ReadNonNegativeDecimal("Enter Customs Fee: ");

            InternationalShipment international =
                new InternationalShipment(
                    code3,
                    desc3,
                    weight3,
                    fee3,
                    address3,
                    country,
                    customsFee);

            PriorityInternationalShipment priority =
                  new PriorityInternationalShipment(
                 code3,
                 desc3,
                 weight3,
                 fee3,
                 address3,
                 country,
                  customsFee);

            priority.GenerateCustomsReport();

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);


            Console.WriteLine("\n Extension Methods ");
            Console.WriteLine(standard.GetSummary());
            Console.WriteLine($"Is Delivered: {standard.IsDelivered()}");


            standard.UpdateTrackingStatus("Delivered");

            Console.WriteLine(standard.GetSummary());
            Console.WriteLine($"Is Delivered: {standard.IsDelivered()}");

            Console.WriteLine("\n Object Copying ");



            Shipment shipment1 = standard;

            Shipment shipment2 = shipment1;

            //


            Console.WriteLine($"Original Shipment: {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment: {shipment2.TrackingCode}");
            Console.WriteLine($"Same Object: {ReferenceEquals(shipment1, shipment2)}");

            Shipment shipment3 = shipment1.CopyShipment();

            Console.WriteLine($"Same Object After Copy: {ReferenceEquals(shipment1, shipment3)}");

            Console.WriteLine("\n Shallow Copy ");

            Shipment shallowShipment = shipment1.ShallowCopy();

            Console.WriteLine($"Original Address: {shipment1.Destination.City}");
            Console.WriteLine($"Copied Address: {shallowShipment.Destination.City}");

            shallowShipment.Destination.City = "Giza";

            Console.WriteLine("After changing copied address:");

            Console.WriteLine($"Original Address: {shipment1.Destination.City}");
            Console.WriteLine($"Copied Address: {shallowShipment.Destination.City}");

            Console.WriteLine($"Same Object: {ReferenceEquals(shipment1, shallowShipment)}");
            Console.WriteLine($"Same Address Object: {ReferenceEquals(shipment1.Destination, shallowShipment.Destination)}");

            Console.WriteLine("\n Deep Copy ");

            Shipment deepShipment = shipment1.DeepCopy();

            Console.WriteLine($"Original Address: {shipment1.Destination.City}");
            Console.WriteLine($"Copied Address: {deepShipment.Destination.City}");

            deepShipment.Destination.City = "Alexandria";

            Console.WriteLine("After changing copied address:");

            Console.WriteLine($"Original Address: {shipment1.Destination.City}");
            Console.WriteLine($"Copied Address: {deepShipment.Destination.City}");

            Console.WriteLine($"Same Object: {ReferenceEquals(shipment1, deepShipment)}");
            Console.WriteLine($"Same Address Object: {ReferenceEquals(shipment1.Destination, deepShipment.Destination)}");


            Console.WriteLine( $"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");




            Shipment[] shipments =
            {
                  standard,
                   express,
                   international
              };




            foreach (Shipment item in shipments)
            {
                item.PrintShipment();
            }

            Console.WriteLine("\n Printing Shipment Details Using Helper ");

            DeliveryHelper.PrintShipmentDetails(standard);

            DeliveryHelper.PrintShipmentDetails(express);

            DeliveryHelper.PrintShipmentDetails(international);

            Console.WriteLine("\n All Shipments ");

            center.PrintAllShipments();


            center.PrintTrackingStatuses();

            DeliveryReport report = new DeliveryReport();

            IInsurable[] insurableShipments =
                {
                 standard,
                 express,
                 international
                };

            foreach (IInsurable item in insurableShipments)
            {
                report.PrintInsurance(item);
            }

            ITrackable[] trackableShipments =
             {
                 standard,
                 express,
                 international
             };


            foreach (ITrackable item in trackableShipments)
            {
                report.PrintShipment(item);
            }


            standard.UpdateWeight(5);
            Console.WriteLine($"Updated Weight: {standard.Weight} KG");

            // 
            standard.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing: {standard.Weight} KG");

            Console.Write("\nEnter Tracking Code to Search: ");

            string searchCode = ReadRequiredText("");

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.Write("\nEnter Tracking Code to Remove: ");

            string removeCode = ReadRequiredText("");

            bool removed = center.RemoveShipment(removeCode);

            if (removed)
                Console.WriteLine("Shipment removed successfully.");
            else
                Console.WriteLine("Shipment not found.");

            Console.WriteLine("\n Remaining Shipments ");

            center.PrintAllShipments();
        }

        static void ReadCommonShipmentData(
            out string trackingCode,
            out string description,
            out decimal weight,
            out decimal deliveryFee,
            out DeliveryAddress destination)
        {
            trackingCode = ReadRequiredText("Enter Tracking Code: ");

            description = ReadRequiredText("Enter Description: ");

            weight = ReadPositiveDecimal("Enter Weight: ");

            deliveryFee = ReadPositiveDecimal("Enter Delivery Fee: ");

            Console.WriteLine("\nEnter Destination Address:");

            string city = ReadRequiredText("Enter City: ");

            string street = ReadRequiredText("Enter Street: ");

            int buildingNumber;

            while (true)
            {
                Console.Write("Enter Building Number: ");

                if (int.TryParse(Console.ReadLine(), out buildingNumber))
                    break;

                Console.WriteLine("Invalid Building Number.");
            }

            destination = new DeliveryAddress(
                city, street, buildingNumber);
        }

        static string ReadRequiredText(string message)
        {
            string value;

            do
            {
                Console.Write(message);

                value = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("Value cannot be empty.");

            } while (string.IsNullOrWhiteSpace(value));

            return value;
        }

        static decimal ReadPositiveDecimal(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value)
                    && value > 0)
                {
                    return value;
                }

                Console.WriteLine("Value must be greater than 0.");
            }
        }

        static decimal ReadNonNegativeDecimal(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value)
                    && value >= 0)
                {
                    return value;
                }

                Console.WriteLine("Value must be 0 or greater.");
            }
        }



            #endregion

            



    }

}


