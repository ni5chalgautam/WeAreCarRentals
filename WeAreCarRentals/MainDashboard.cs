namespace WeAreCars
{
    public partial class MainDashboard : Form
    {
        // Constructor to initialize the MainDashboard form
        public MainDashboard()
        {
            InitializeComponent(); // Initialize the components (controls like buttons, labels, etc.)
        }

        // Event handler for the 'New Booking' button click
        private void btnNewBooking_Click(object sender, EventArgs e)
        {
            // Open the BookingForm as a modal dialog (blocking interaction with other forms until closed)
            new BookingForm().ShowDialog();
        }

        // Event handler for the 'View Rented Cars' button click
        private void btnViewRented_Click(object sender, EventArgs e)
        {
            // Open the RentedCarsListForm as a modal dialog (blocking interaction with other forms until closed)
            new RentedCarsListForm().ShowDialog();
        }

        // Event handler that runs when the form is loaded
        private void MainDashboard_Load(object sender, EventArgs e)
        {
            
        }
    }
}
