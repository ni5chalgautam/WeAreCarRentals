using System;
using System.Windows.Forms;

namespace WeAreCars
{
    public partial class RentedCarsListForm : Form
    {
        // Constructor to initialize the form
        public RentedCarsListForm()
        {
            InitializeComponent();
        }

        // Event handler that runs when the form is loaded
        private void RentedCarsListForm_Load(object sender, EventArgs e)
        {
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                new System.Drawing.Point(0, 0), new System.Drawing.Point(0, this.ClientSize.Height),
                System.Drawing.Color.FromArgb(0, 102, 204), System.Drawing.Color.FromArgb(0, 204, 255)))
            {
                this.CreateGraphics().FillRectangle(brush, this.ClientRectangle);
            }
            // Load bookings from the "bookings.txt" file using the BookingManager class
            BookingManager.LoadBookings();

            
            dgvRentals.DataSource = null; 
            dgvRentals.DataSource = BookingManager.Bookings;
        }

        // Event handler for the Close button
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvRentals_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
