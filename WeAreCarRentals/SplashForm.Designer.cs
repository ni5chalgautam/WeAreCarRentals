namespace WeAreCars
{
    partial class SplashForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Timer timerSplash;
        private System.Windows.Forms.Label lblWelcome;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            timerSplash = new System.Windows.Forms.Timer(components);
            lblWelcome = new Label();
            SuspendLayout();
            // 
            // timerSplash
            // 
            timerSplash.Interval = 3000;
            timerSplash.Tick += timerSplash_Tick;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(40, 180);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(480, 54);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome to WeAreCars!";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            lblWelcome.Click += lblWelcome_Click;
            // 
            // SplashForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(540, 450);
            Controls.Add(lblWelcome);
            FormBorderStyle = FormBorderStyle.None;
            Name = "SplashForm";
            Opacity = 0.9D;
            StartPosition = FormStartPosition.CenterScreen;
            Load += SplashForm_Load;
            Paint += SplashForm_Paint;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
