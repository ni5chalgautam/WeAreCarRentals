namespace WeAreCars
{
    partial class MainDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnNewBooking;
        private Button btnViewRented;
        private Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnNewBooking = new Button();
            btnViewRented = new Button();
            lblTitle = new Label();

            SuspendLayout();

            // 
            // btnNewBooking
            // 
            btnNewBooking.BackColor = Color.FromArgb(46, 204, 113); // Green shade
            btnNewBooking.FlatStyle = FlatStyle.Flat;
            btnNewBooking.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnNewBooking.ForeColor = Color.White;
            btnNewBooking.Location = new Point(67, 154);
            btnNewBooking.Name = "btnNewBooking";
            btnNewBooking.Size = new Size(267, 60);
            btnNewBooking.TabIndex = 0;
            btnNewBooking.Text = "New Booking";
            btnNewBooking.UseVisualStyleBackColor = false;
            btnNewBooking.Click += btnNewBooking_Click;

            // 
            // btnViewRented
            // 
            btnViewRented.BackColor = Color.FromArgb(52, 152, 219); // Blue shade
            btnViewRented.FlatStyle = FlatStyle.Flat;
            btnViewRented.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnViewRented.ForeColor = Color.White;
            btnViewRented.Location = new Point(67, 247);
            btnViewRented.Name = "btnViewRented";
            btnViewRented.Size = new Size(267, 60);
            btnViewRented.TabIndex = 1;
            btnViewRented.Text = "View Rented Cars";
            btnViewRented.UseVisualStyleBackColor = false;
            btnViewRented.Click += btnViewRented_Click;

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(50, 50);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(300, 41);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "WeAreCars Dashboard";

            // 
            // MainDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(44, 62, 80); // Dark theme background
            ClientSize = new Size(400, 400);
            Controls.Add(lblTitle);
            Controls.Add(btnViewRented);
            Controls.Add(btnNewBooking);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "MainDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Main Dashboard";
            Load += MainDashboard_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
