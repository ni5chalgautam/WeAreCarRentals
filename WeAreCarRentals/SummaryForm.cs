using System;
using System.IO;
using System.Windows.Forms;

namespace WeAreCars
{
    public partial class SummaryForm : Form
    {
        private readonly Booking? _booking;
        private readonly Form? _bookingForm; // Reference to the booking form

        /// <summary>
        /// Parameterless constructor for the designer.
        /// </summary>
        public SummaryForm()
        {
            InitializeComponent();
            // Do not call DisplayBookingDetails here, as _booking is null in design mode
        }

        /// <summary>
        /// Main constructor for runtime use.
        /// </summary>
        public SummaryForm(Booking booking, Form bookingForm)
        {
            InitializeComponent();
            _booking = booking;
            _bookingForm = bookingForm;
            DisplayBookingDetails();
        }

        /// <summary>
        /// Displays booking details in the summary label.
        /// </summary>
        private void DisplayBookingDetails()
        {
            if (_booking == null)
            {
                lblSummary.Text = "No booking details available.";
                return;
            }

            lblSummary.Text = $"Booking Summary\n\n" +
                             $"Name: {_booking.FirstName} {_booking.Surname}\n" +
                             $"Address: {_booking.Address}\n" +
                             $"Age: {_booking.Age}\n" +
                             $"Days: {_booking.NumberOfDays}\n" +
                             $"Car Type: {_booking.CarType}\n" +
                             $"Fuel Type: {_booking.FuelType}\n" +
                             $"Extras: {(_booking.UnlimitedMileage ? "Unlimited Mileage " : "")}" +
                             $"{(_booking.BreakdownCover ? "Breakdown Cover" : "")}\n\n" +
                             $"Total Price: {_booking.TotalPrice:C}";
        }

        /// <summary>
        /// Event handler for the "Confirm" button click.
        /// Saves the booking, writes to file, and closes both forms.
        /// </summary>
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (_booking != null)
            {
                BookingManager.SaveBooking(_booking);
                SaveBookingToFile();
            }

            // Close the booking form if available, then close this summary form
            _bookingForm?.Close();
            this.Close();
        }

        /// <summary>
        /// Event handler for the "Back" button click.
        /// Only closes the summary form.
        /// </summary>
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Writes booking data to a file.
        /// </summary>
        private void SaveBookingToFile()
        {
            if (_booking == null) return;

            string filePath = "bookings.txt";
            using (StreamWriter writer = new StreamWriter(filePath, append: true))
            {
                writer.WriteLine("Booking Confirmed:");
                writer.WriteLine($"Name: {_booking.FirstName} {_booking.Surname}");
                writer.WriteLine($"Address: {_booking.Address}");
                writer.WriteLine($"Age: {_booking.Age}");
                writer.WriteLine($"Days: {_booking.NumberOfDays}");
                writer.WriteLine($"Car Type: {_booking.CarType}");
                writer.WriteLine($"Fuel Type: {_booking.FuelType}");
                writer.WriteLine($"Extras: {(_booking.UnlimitedMileage ? "Unlimited Mileage " : "")}" +
                                 $"{(_booking.BreakdownCover ? "Breakdown Cover" : "")}");
                writer.WriteLine($"Total Price: {_booking.TotalPrice:C}");
                writer.WriteLine("-----------------------------------------------------");
            }
        }

        /// <summary>
        /// Paints a gradient background when the form loads.
        /// </summary>
        private void SummaryForm_Load(object sender, EventArgs e)
        {
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                new System.Drawing.Point(0, 0), new System.Drawing.Point(0, this.ClientSize.Height),
                System.Drawing.Color.FromArgb(0, 102, 204), System.Drawing.Color.FromArgb(0, 204, 255)))
            {
                this.CreateGraphics().FillRectangle(brush, this.ClientRectangle);
            }
        }

        private void panelSummary_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
