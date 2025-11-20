using System;
using System.Windows.Forms;

namespace WeAreCars
{
    public partial class BookingForm : Form
    {
        public BookingForm()
        {
            InitializeComponent();
            
            chkLicense_CheckedChanged(this, EventArgs.Empty);
        }

        // Event handler: enables or disables form fields based on the "Has Driving License" checkbox
        private void chkLicense_CheckedChanged(object sender, EventArgs e)
        {
            bool enabled = chkLicense.Checked;

            // Enable or disable form inputs
            txtFirstName.Enabled = enabled;
            txtSurname.Enabled = enabled;
            txtAddress.Enabled = enabled;
            numAge.Enabled = enabled;
            numDays.Enabled = enabled;
            cmbCarType.Enabled = enabled;
            cmbFuelType.Enabled = enabled;
            chkUnlimited.Enabled = enabled;
            chkBreakdown.Enabled = enabled;
            btnSubmit.Enabled = enabled;
        }

        // Event handler: processes the form submission when "Submit" button is clicked
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // Validate all required fields before submission
            if (ValidateForm())
            {
                // Calculate total price using BookingManager
                decimal total = BookingManager.CalculateTotal(
                    (int)numDays.Value,
                    cmbCarType.Text,
                    cmbFuelType.Text,
                    chkUnlimited.Checked,
                    chkBreakdown.Checked);

                // Create a Booking object from form data
                var booking = new Booking
                {
                    FirstName = txtFirstName.Text,
                    Surname = txtSurname.Text,
                    Address = txtAddress.Text,
                    Age = (int)numAge.Value,
                    HasDrivingLicense = chkLicense.Checked,
                    NumberOfDays = (int)numDays.Value,
                    CarType = cmbCarType.Text,
                    FuelType = cmbFuelType.Text,
                    UnlimitedMileage = chkUnlimited.Checked,
                    BreakdownCover = chkBreakdown.Checked,
                    TotalPrice = total
                };

                // Show summary form and save booking if user confirms
                using (var summary = new SummaryForm(booking, this))
                {
                    summary.ShowDialog();
                    // The SummaryForm will close this form if confirmed
                }
            }
        }

        // Validates all input fields and displays appropriate error messages
        private bool ValidateForm()
        {
            bool isValid = true;

            // Has Driving License validation
            if (!chkLicense.Checked)
            {
                errorProvider.SetError(chkLicense, "Driving license is required");
                isValid = false;
            }
            else errorProvider.SetError(chkLicense, "");

            // First Name validation
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                errorProvider.SetError(txtFirstName, "First name is required");
                isValid = false;
            }
            else errorProvider.SetError(txtFirstName, "");

            // Surname validation
            if (string.IsNullOrWhiteSpace(txtSurname.Text))
            {
                errorProvider.SetError(txtSurname, "Surname is required");
                isValid = false;
            }
            else errorProvider.SetError(txtSurname, "");

            // Address validation
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                errorProvider.SetError(txtAddress, "Address is required");
                isValid = false;
            }
            else errorProvider.SetError(txtAddress, "");

            // Car Type selection validation
            if (cmbCarType.SelectedIndex == -1)
            {
                errorProvider.SetError(cmbCarType, "Please select a car type");
                isValid = false;
            }
            else errorProvider.SetError(cmbCarType, "");

            // Fuel Type selection validation
            if (cmbFuelType.SelectedIndex == -1)
            {
                errorProvider.SetError(cmbFuelType, "Please select a fuel type");
                isValid = false;
            }
            else errorProvider.SetError(cmbFuelType, "");

            return isValid;
        }

        // Event handler: closes the form when "Cancel" button is clicked
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close(); // Close the booking form without saving
        }

        // Placeholder for label click (can be safely ignored or removed)
        private void lblFirstName_Click(object sender, EventArgs e) { }

        // Placeholder for surname text change event (not used)
        private void txtSurname_TextChanged(object sender, EventArgs e) { }

        // Placeholder for form load event (not used)
        private void BookingForm_Load(object sender, EventArgs e) { }

        private void BookingForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
