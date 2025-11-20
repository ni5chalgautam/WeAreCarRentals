using System.Collections.Generic;
using System.IO;

namespace WeAreCars
{
    public static class BookingManager
    {
        // Define the file path where bookings will be saved
        private static readonly string FilePath = "bookings.txt";

        // List to store all bookings in memory
        public static List<Booking> Bookings { get; } = new List<Booking>();

        // Method to save a new booking to the file and the list
        public static void SaveBooking(Booking booking)
        {
            // Open the file in append mode and write the booking details
            using (StreamWriter sw = new StreamWriter(FilePath, true))
            {
                sw.WriteLine(booking.ToString());
            }
            // Add the booking to the in-memory list
            Bookings.Add(booking);
        }

        // Method to load all bookings from the file into the list
        public static void LoadBookings()
        {
            // Clear any existing bookings in memory
            Bookings.Clear();
            // Check if the file exists before reading it
            if (File.Exists(FilePath))
            {
                // Read each line from the file and add it as a Booking object
                foreach (var line in File.ReadAllLines(FilePath))
                {
                    var parts = line.Split('|');
                    if (parts.Length == 11)
                    {
                        Bookings.Add(Booking.FromString(line));
                    }
                }
            }
        }

        // Method to calculate the total price based on user selections
        public static decimal CalculateTotal(int days, string carType, string fuelType, bool unlimitedMileage, bool breakdownCover)
        {
            // Base price for rental based on the number of days
            decimal basePrice = 25 * days;

            // Additional cost based on the type of car selected
            decimal carCost = carType switch
            {
                "Family Car" => 10 * days, // Family Car price
                "Sports Car" => 20 * days, // Sports Car price
                "SUV" => 15 * days,        // SUV price
                _ => 0                     // Default if no valid car type
            };

            // Additional cost based on the type of fuel selected
            decimal fuelCost = fuelType switch
            {
                "Diesel" => 5 * days,        // Diesel fuel cost
                "Hybrid" => 7 * days,        // Hybrid fuel cost
                "Full Electric" => 10 * days, // Full Electric fuel cost
                _ => 0                       // Default if no valid fuel type
            };

            // Additional cost for selected extras (unlimited mileage and breakdown cover)
            decimal extras = (unlimitedMileage ? 10 * days : 0) + (breakdownCover ? 2 * days : 0);

            // Return the total cost by summing all the charges
            return basePrice + carCost + fuelCost + extras;
        }
    }
}
