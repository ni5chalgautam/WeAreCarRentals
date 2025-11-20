using System;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WeAreCars
{
    public partial class SplashForm : Form
    {
        // Constructor for SplashForm
        public SplashForm()
        {
            InitializeComponent(); // Initialize the form components
        }

        // Event handler that gets triggered when the form loads
        private void SplashForm_Load(object sender, EventArgs e)
        {
            timerSplash.Start(); // Start the timer when the splash form loads
        }

        // Event handler for the timer tick event
        private void timerSplash_Tick(object sender, EventArgs e)
        {
            timerSplash.Stop(); // Stop the timer after it ticks
            this.Hide(); // Hide the splash form
            new LoginForm().Show(); // Show the LoginForm after the splash form
        }
        private void SplashForm_Paint(object sender, PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle,
                   Color.FromArgb(52, 143, 80), // Green gradient start
                   Color.FromArgb(86, 180, 211), // Blue gradient end
                   90F))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }
    }
}
