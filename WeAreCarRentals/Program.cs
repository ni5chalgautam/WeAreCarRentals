using System;
using System.Windows.Forms;

namespace WeAreCars
{
    // The entry point class for the application
    static class Program
    {
        // Main method: marks the starting point of the application
        [STAThread] // Indicates that the COM threading model for the application is single-threaded apartment
        static void Main()
        {
            // Enables visual styles for the application (modern look for controls)
            Application.EnableVisualStyles();

            // Ensures that text is rendered using GDI+ for better compatibility
            Application.SetCompatibleTextRenderingDefault(false);

            // Launches the first form of the application: SplashForm
            Application.Run(new SplashForm());
        }
    }
}
