using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Assignment03
{
    internal class Smart_Delivery
    {
        // Question 1: Update Shipment Class

        public struct DeliveryAddress
        {
            public string City;
            public string Street;
            public int BuildingNumber;

            public DeliveryAddress(string city, string street, int buildingNumber)
            {
                City = city;
                Street = street;
                BuildingNumber = buildingNumber;
            }

            public string GetFullAddress()
            {
                return BuildingNumber + " " + Street + ", " + City;
            }
        }

        public class Shipment
        {
            private string trackingCode;
            private string description;
            private double weight;
            private decimal deliveryFee;

            public DeliveryAddress Destination { get; set; }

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

            public double Weight
            {
                get { return weight; }
                set
                {
                    if (value > 0)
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

            public virtual decimal EstimatedCost
            {
                get { return DeliveryFee + ((decimal)Weight * 5); }
            }

            public Shipment(string trackingCode)
            {
                this.trackingCode =
                    string.IsNullOrWhiteSpace(trackingCode)
                    ? "Unknown" : trackingCode;

                description = "Unknown";
                weight = 1;
                deliveryFee = 50;

                Destination = new DeliveryAddress("Unknown", "Unknown", 0);
            }

            public Shipment(
                string trackingCode,
                string description,
                double weight,
                decimal deliveryFee,
                DeliveryAddress destination)
            {
                this.trackingCode =
                    string.IsNullOrWhiteSpace(trackingCode)
                    ? "Unknown" : trackingCode;

                this.description =
                    string.IsNullOrWhiteSpace(description)
                    ? "Unknown" : description;

                this.weight = weight > 0 ? weight : 1;
                this.deliveryFee = deliveryFee > 0 ? deliveryFee : 50;

                Destination = destination;
            }

            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                    DeliveryFee = newFee;
            }

            public void UpdateWeight(double newWeight)
            {
                if (newWeight > 0)
                    Weight = newWeight;
            }

            public void UpdateWeight(double newWeight, double extraPackingWeight)
            {
                if (newWeight > 0 && extraPackingWeight >= 0)
                    Weight = newWeight + extraPackingWeight;
            }

            public virtual void PrintShipment()
            {
                Console.WriteLine("Tracking Code: " + TrackingCode);
                Console.WriteLine("Description: " + Description);
                Console.WriteLine("Weight: " + Weight + " KG");
                Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");
                Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
            }
        }

        // Question 2: Constructor Chaining

        public class StandardShipment : Shipment
        {
            public StandardShipment(
                string trackingCode,
                string description,
                double weight,
                decimal deliveryFee,
                DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
            }

            // Question 4: Override PrintShipment

            public override void PrintShipment()
            {
                Console.WriteLine("\nStandard Shipment");
                base.PrintShipment();
            }
        }

        public class ExpressShipment : Shipment
        {
            private decimal extraFee;

            public decimal ExtraFee
            {
                get { return extraFee; }
                set
                {
                    if (value >= 0)
                        extraFee = value;
                }
            }

            public ExpressShipment(
                string trackingCode,
                string description,
                double weight,
                decimal deliveryFee,
                DeliveryAddress destination,
                decimal extraFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                ExtraFee = extraFee;
            }

            // Question 3: Override EstimatedCost

            public override decimal EstimatedCost
            {
                get
                {
                    return DeliveryFee + ((decimal)Weight * 5) + ExtraFee;
                }
            }

            // Question 4: Override PrintShipment

            public override void PrintShipment()
            {
                Console.WriteLine("\nExpress Shipment");
                Console.WriteLine("Tracking Code: " + TrackingCode);
                Console.WriteLine("Description: " + Description);
                Console.WriteLine("Weight: " + Weight + " KG");
                Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");
                Console.WriteLine("Extra Fee: " + ExtraFee + " EGP");
                Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
            }
        }

        public class InternationalShipment : Shipment
        {
            private string destinationCountry;
            private decimal customsFee;

            public string DestinationCountry
            {
                get { return destinationCountry; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        destinationCountry = value;
                }
            }

            public decimal CustomsFee
            {
                get { return customsFee; }
                set
                {
                    if (value >= 0)
                        customsFee = value;
                }
            }

            public InternationalShipment(
                string trackingCode,
                string description,
                double weight,
                decimal deliveryFee,
                DeliveryAddress destination,
                string destinationCountry,
                decimal customsFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                DestinationCountry = destinationCountry;
                CustomsFee = customsFee;
            }

            // Question 3: Override EstimatedCost

            public override decimal EstimatedCost
            {
                get
                {
                    return DeliveryFee + ((decimal)Weight * 5) + CustomsFee;
                }
            }

            // Question 4: Override PrintShipment

            public override void PrintShipment()
            {
                Console.WriteLine("\nInternational Shipment");
                Console.WriteLine("Tracking Code: " + TrackingCode);
                Console.WriteLine("Description: " + Description);
                Console.WriteLine("Weight: " + Weight + " KG");
                Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");
                Console.WriteLine("Destination Country: " + DestinationCountry);
                Console.WriteLine("Customs Fee: " + CustomsFee + " EGP");
                Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
            }

            // Question 9: Sealed Method

            public virtual void GenerateCustomsReport()
            {
                Console.WriteLine("Customs Report Generated Successfully.");
            }
        }

        // Question 5: Class Relationships

        public class Driver
        {
            public int DriverId { get; set; }
            public string FullName { get; set; }
            public string PhoneNumber { get; set; }

            public Driver(int driverId, string fullName, string phoneNumber)
            {
                DriverId = driverId;
                FullName = fullName;
                PhoneNumber = phoneNumber;
            }
        }

        // Question 6: Update DeliveryCenter

        public class DeliveryCenter
        {
            public string CenterName { get; set; }

            public Driver Driver { get; set; }

            private Shipment[] shipments;
            private int count;

            public DeliveryCenter()
            {
                shipments = new Shipment[20];
                count = 0;
            }

            public Shipment this[int index]
            {
                get
                {
                    if (index >= 0 && index < count)
                        return shipments[index];

                    return default;
                }
                set
                {
                    if (index >= 0 && index < count)
                        shipments[index] = value;
                }
            }

            public Shipment this[string trackingCode]
            {
                get
                {
                    for (int i = 0; i < count; i++)
                    {
                        if (shipments[i].TrackingCode == trackingCode)
                            return shipments[i];
                    }

                    return default;
                }
            }

            public bool AddShipment(Shipment shipment)
            {
                if (shipment == null || count >= 20)
                    return false;

                shipments[count] = shipment;
                count++;

                return true;
            }

            public bool RemoveShipment(string trackingCode)
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        for (int j = i; j < count - 1; j++)
                        {
                            shipments[j] = shipments[j + 1];
                        }

                        count--;
                        shipments[count] = null;

                        return true;
                    }
                }

                return false;
            }

            public void PrintAllShipments()
            {
                Console.WriteLine("Delivery Center");
                Console.WriteLine("Driver: " + Driver.FullName);

                for (int i = 0; i < count; i++)
                {
                    Console.WriteLine("--------------------");
                    shipments[i].PrintShipment();
                }
            }
        }

        // Question 7: Create DeliveryHelper

        public static class DeliveryHelper
        {
            public static void PrintShipmentDetails(Shipment shipment)
            {
                shipment.PrintShipment();
            }
        }

        // Question 8: Sealed Class

        public sealed class CompletedShipment : Shipment
        {
            public CompletedShipment(
                string trackingCode,
                string description,
                double weight,
                decimal deliveryFee,
                DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
            }
        }

        // Question 9: Sealed Method

        public class PriorityInternationalShipment : InternationalShipment
        {
            public PriorityInternationalShipment(
                string trackingCode,
                string description,
                double weight,
                decimal deliveryFee,
                DeliveryAddress destination,
                string destinationCountry,
                decimal customsFee)
                : base(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    destination,
                    destinationCountry,
                    customsFee)
            {
            }

            public sealed override void GenerateCustomsReport()
            {
                Console.WriteLine("Priority Customs Report Generated.");
            }
        }
    }
}

          
           
