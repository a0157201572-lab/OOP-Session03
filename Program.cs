using System.Numerics;
using System.Xml.Linq;
using static OOP_Assignment03.Smart_Delivery;

namespace OOP_Assignment03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part 1
            #region Q1
            //  a) What is the difference between Method Overloading and Method Overriding?
            //   1-Method Overloading: Creating multiple methods with the same name but different parameters in the same class.
            //   2- Method Overriding: Redefining a virtual method from the base class in a derived class using the override keyword.
            //---------------------------------------------------------------------------------------
            //  b) What is the difference between Static Binding and Dynamic Binding?
            // 1-Static Binding: The method call is resolved at compile time.
            // 2-Dynamic Binding: The method call is resolved at runtime depending on the actual object type.


            #endregion

            #region Q2
            //   a) What is the purpose of the sealed keyword when applied to a class?
            //     The sealed keyword prevents other classes from inheriting from that class.

            //-------------------------------------------------------------------------------
            //   b) What is the difference between a sealed class and a sealed method?
            //    1- Sealed Class: Prevents inheritance.
            //    2-Sealed Method: Prevents overriding of a virtual method in derived classes.

            //-------------------------------------------------------------------------------
            //  c) Can a sealed method be overridden? Why?
            //  No.A sealed method cannot be overridden again because it prevents further modification in derived classes.

            #endregion


            #endregion

            #region part 2

            // Question 10: 


            Smart_Delivery.Driver driver =
                    new Smart_Delivery.Driver(
                        1, "Ahmed Mohamed", "01000000000");

                Smart_Delivery.DeliveryCenter center =
                    new Smart_Delivery.DeliveryCenter();

                Console.Write("Enter Center Name: ");
                center.CenterName = Console.ReadLine();

                center.Driver = driver;

                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine("\nEnter Shipment " + (i + 1) + " Data");

                    Console.Write("Tracking Code: ");
                    string code = Console.ReadLine();

                    Console.Write("Description: ");
                    string description = Console.ReadLine();

                    Console.Write("Weight: ");
                    double weight = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Delivery Fee: ");
                    decimal fee = Convert.ToDecimal(Console.ReadLine());

                    Console.Write("City: ");
                    string city = Console.ReadLine();

                    Console.Write("Street: ");
                    string street = Console.ReadLine();

                    Console.Write("Building Number: ");
                    int building = Convert.ToInt32(Console.ReadLine());

                    Smart_Delivery.DeliveryAddress address =
                        new Smart_Delivery.DeliveryAddress(
                            city, street, building);

                    Smart_Delivery.Shipment shipment;

                    if (i == 0)
                    {
                        shipment = new Smart_Delivery.StandardShipment(
                            code, description, weight, fee, address);
                    }
                    else if (i == 1)
                    {
                        Console.Write("Extra Fee: ");
                        decimal extraFee =
                            Convert.ToDecimal(Console.ReadLine());

                        shipment = new Smart_Delivery.ExpressShipment(
                            code, description, weight, fee, address, extraFee);
                    }
                    else
                    {
                        Console.Write("Destination Country: ");
                        string country = Console.ReadLine();

                        Console.Write("Customs Fee: ");
                        decimal customsFee =
                            Convert.ToDecimal(Console.ReadLine());

                        shipment = new Smart_Delivery.InternationalShipment(
                            code, description, weight, fee, address,
                            country, customsFee);
                    }

                    if (center.AddShipment(shipment))
                        Console.WriteLine("Shipment added successfully.");
                    else
                        Console.WriteLine("Delivery Center is full.");
                }

                Console.WriteLine("\n--- All Shipments ---");
                center.PrintAllShipments();

                Console.WriteLine("\n--- Printing Using DeliveryHelper ---");

                for (int i = 0; i < 3; i++)
                {
                    Smart_Delivery.DeliveryHelper.PrintShipmentDetails(
                        center[i]);
                }

                Console.WriteLine("\n--- Updating Weight ---");

                Smart_Delivery.Shipment firstShipment = center[0];

                Console.WriteLine("Original Weight : " +
                                  firstShipment.Weight + " KG");

                firstShipment.UpdateWeight(5);

                Console.WriteLine("Updated Weight : " +
                                  firstShipment.Weight + " KG");

                firstShipment.UpdateWeight(5, 0.5);

                Console.WriteLine("Updated Weight After Packing : " +
                                  firstShipment.Weight + " KG");

                Console.WriteLine("\n--- Printing Using Shipment[] ---");

                Smart_Delivery.Shipment[] mixedShipments =
                {
                center[0],
                center[1],
                center[2]
            };

                foreach (Smart_Delivery.Shipment shipment in mixedShipments)
                {
                    shipment.PrintShipment();
                }

                Console.WriteLine("\n--- Sealed Class Demonstration ---");

                Smart_Delivery.CompletedShipment completed =
                    new Smart_Delivery.CompletedShipment(
                        "SH004",
                        "Completed Package",
                        2,
                        50,
                        new Smart_Delivery.DeliveryAddress(
                            "Cairo", "Main Street", 10));

                completed.PrintShipment();

                Console.WriteLine("\n--- Sealed Method Demonstration ---");

                Smart_Delivery.PriorityInternationalShipment priority =
                    new Smart_Delivery.PriorityInternationalShipment(
                        "SH005",
                        "Priority Package",
                        4,
                        100,
                        new Smart_Delivery.DeliveryAddress(
                            "Berlin", "Central Street", 5),
                        "Germany",
                        80);

                priority.GenerateCustomsReport();

                Console.WriteLine("\n--- Search Shipment ---");

                Console.Write("Enter a tracking code to search: ");
                string searchCode = Console.ReadLine();

                Smart_Delivery.Shipment found = center[searchCode];

                if (found != null)
                {
                    Console.WriteLine("Shipment found:");
                    found.PrintShipment();
                }
                else
                {
                    Console.WriteLine("Shipment not found.");
                }

                Console.WriteLine("\n--- Remove Shipment ---");

                Console.Write("Enter tracking code to remove: ");
                string removeCode = Console.ReadLine();

                if (center.RemoveShipment(removeCode))
                    Console.WriteLine("Shipment removed successfully.");
                else
                    Console.WriteLine("Shipment not found.");

                Console.WriteLine("\n--- Remaining Shipments ---");
                center.PrintAllShipments();
            }
        }
    }


 
            #endregion

