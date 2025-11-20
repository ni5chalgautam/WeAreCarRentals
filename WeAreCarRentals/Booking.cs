using System;
using System.Globalization;

namespace WeAreCars
{
    // The Booking class holds the details of a customer's car rental booking
    public class Booking
    {
        public string FirstName { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int Age { get; set; }
        public bool HasDrivingLicense { get; set; }
        public int NumberOfDays { get; set; }
        public string CarType { get; set; } = string.Empty;
        public string FuelType { get; set; } = string.Empty;
        public bool UnlimitedMileage { get; set; }
        public bool BreakdownCover { get; set; }
        public decimal TotalPrice { get; set; }

        // Converts the booking object to a single string line (used for file storage or display)
        public override string ToString()
        {
            // Use InvariantCulture for consistent decimal formatting
            return string.Join('|',
                FirstName,
                Surname,
                Address,
                Age,
                HasDrivingLicense,
                NumberOfDays,
                CarType,
                FuelType,
                UnlimitedMileage,
                BreakdownCover,
                TotalPrice.ToString(CultureInfo.InvariantCulture)
            );
        }

        // Creates a Booking object from a string line (e.g., when reading from a file)
        public static Booking FromString(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                throw new ArgumentException("Input line is null or empty.", nameof(line));

            var parts = line.Split('|');

            if (parts.Length != 11)
                throw new ArgumentException($"Invalid booking data format. Expected 11 fields, got {parts.Length}.", nameof(line));

            return new Booking
            {
                FirstName = parts[0],
                Surname = parts[1],
                Address = parts[2],
                Age = int.TryParse(parts[3], out var age) ? age : throw new ArgumentException("Invalid age format."),
                HasDrivingLicense = bool.TryParse(parts[4], out var hasLicense) ? hasLicense : throw new ArgumentException("Invalid driving license format."),
                NumberOfDays = int.TryParse(parts[5], out var days) ? days : throw new ArgumentException("Invalid number of days format."),
                CarType = parts[6],
                FuelType = parts[7],
                UnlimitedMileage = bool.TryParse(parts[8], out var unlimited) ? unlimited : throw new ArgumentException("Invalid unlimited mileage format."),
                BreakdownCover = bool.TryParse(parts[9], out var breakdown) ? breakdown : throw new ArgumentException("Invalid breakdown cover format."),
                TotalPrice = decimal.TryParse(parts[10], NumberStyles.Number, CultureInfo.InvariantCulture, out var price) ? price : throw new ArgumentException("Invalid total price format.")
            };
        }
    }
}
