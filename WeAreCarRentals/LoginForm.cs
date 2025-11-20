using System.Windows.Forms;

namespace WeAreCars
{
    public partial class LoginForm : Form
    {
        // Constructor to initialize the LoginForm
        public LoginForm()
        {
            InitializeComponent(); // Initialize the components (controls like textboxes, buttons, etc.)
        }

        // Event handler for the login button click
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Check if the username and password match the predefined credentials
            if (txtUsername.Text == "sta001" && txtPassword.Text == "givemethekeys123")
            {
                // If valid, show the main dashboard and hide the login form
                new MainDashboard().Show();
                this.Hide();
            }
            else
            {
                // If invalid, show an error message
                MessageBox.Show("Invalid credentials.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Event handler that runs when the form is loaded
        private void LoginForm_Load(object sender, EventArgs e)
        {
        }
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
        }

    }
}
