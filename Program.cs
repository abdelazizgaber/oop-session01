

using System;

namespace SmartDeliveryManagementSystem01
{
    internal class Program
    {
        static string ReadText()
        {
            return Console.ReadLine() ?? string.Empty;
        }

        static double ReadDouble()
        {
            while (true)
            {
                if (double.TryParse(ReadText(), out double value) && value > 0)
                    return value;

                Console.Write("Enter a valid positive number: ");
            }
        }

        static decimal ReadDecimal()
        {
            while (true)
            {
                if (decimal.TryParse(ReadText(), out decimal value) && value > 0)
                    return value;

                Console.Write("Enter a valid positive amount: ");
            }
        }

        static int ReadInteger()
        {
            while (true)
            {
                if (int.TryParse(ReadText(), out int value) && value > 0)
                    return value;

                Console.Write("Enter a valid building number: ");
            }
        }

        static void Main(string[] args)
        {
            // Question 1:
            // a) DeliveryAddress is a struct, so it is a value type.
            // Copying it creates an independent copy.
            // Changing the copy does not affect the original.
            //
            // b) Customer is a class, so it is a reference type.
            // Copying it copies the reference.
            // Both variables refer to the same object.
            // Changing the object through one variable affects the other.

            // Question 2:
            // a) Public fields allow direct access to data.
            // There is no validation for invalid values.
            // The internal state cannot be properly protected.
            //
            // b) Private fields protect the internal data.
            // Public properties control access to these fields.
            // Properties allow validation before changing values.

            DeliveryCenter center = new DeliveryCenter();

            Console.WriteLine("Smart Delivery Management System");
            Console.WriteLine("--------------------------------");

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter Shipment {i + 1} Information");

                Console.Write("Tracking Code: ");
                string trackingCode = ReadText();

                while (string.IsNullOrWhiteSpace(trackingCode))
                {
                    Console.Write("Enter a valid tracking code: ");
                    trackingCode = ReadText();
                }

                Console.Write("Description: ");
                string description = ReadText();

                while (string.IsNullOrWhiteSpace(description))
                {
                    Console.Write("Enter a valid description: ");
                    description = ReadText();
                }

                Console.Write("Weight: ");
                double weight = ReadDouble();

                Console.Write("Delivery Fee: ");
                decimal deliveryFee = ReadDecimal();

                Console.Write("City: ");
                string city = ReadText();

                Console.Write("Street: ");
                string street = ReadText();

                Console.Write("Building Number: ");
                int buildingNumber = ReadInteger();

                DeliveryAddress address =
                    new DeliveryAddress(city, street, buildingNumber);

                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address
                );

                if (center.AddShipment(shipment))
                    Console.WriteLine("Shipment added successfully.");
                else
                    Console.WriteLine("Delivery center is full.");
            }

            Console.WriteLine("\nAll Shipments");
            Console.WriteLine("--------------------------------");

            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
                Console.WriteLine();
            }

            Console.Write("Enter Tracking Code to Search: ");
            string searchCode = ReadText();

            Shipment foundShipment = center[searchCode];

            if (!string.IsNullOrEmpty(foundShipment.TrackingCode))
            {
                Console.WriteLine("\nShipment Found");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine("\nDeliveryAddress Copy Demonstration");

            DeliveryAddress original =
                new DeliveryAddress("Cairo", "Nasr City", 10);

            DeliveryAddress copy = original;

            copy.City = "Alexandria";
            copy.Street = "Smouha";

            Console.WriteLine("Original Address: " + original.GetFullAddress());
            Console.WriteLine("Copied Address: " + copy.GetFullAddress());

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}

