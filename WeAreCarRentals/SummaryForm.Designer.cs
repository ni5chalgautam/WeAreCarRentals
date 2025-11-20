namespace WeAreCars
{
    partial class SummaryForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelSummary;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnBack;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>
        /// Initialize the form and its controls with a modern, attractive layout.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            panelSummary = new Panel();
            lblSummary = new Label();
            btnConfirm = new Button();
            btnBack = new Button();
            panelSummary.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 102, 204);
            lblTitle.Location = new Point(24, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(317, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Booking Summary";
            // 
            // panelSummary
            // 
            panelSummary.BackColor = Color.FromArgb(245, 250, 255);
            panelSummary.BorderStyle = BorderStyle.FixedSingle;
            panelSummary.Controls.Add(lblSummary);
            panelSummary.Location = new Point(24, 75);
            panelSummary.Name = "panelSummary";
            panelSummary.Padding = new Padding(16);
            panelSummary.Size = new Size(419, 359);
            panelSummary.TabIndex = 1;
            panelSummary.Paint += panelSummary_Paint;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Segoe UI", 12F);
            lblSummary.ForeColor = Color.FromArgb(30, 30, 30);
            lblSummary.Location = new Point(10, 10);
            lblSummary.MaximumSize = new Size(380, 0);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(107, 28);
            lblSummary.TabIndex = 2;
            lblSummary.Text = "Summary...";
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.FromArgb(0, 123, 255);
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(35, 450);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(160, 50);
            btnConfirm.TabIndex = 3;
            btnConfirm.Text = "Confirm";
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Click += btnSubmit_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(220, 53, 69);
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(239, 450);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(160, 50);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // SummaryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(467, 557);
            Controls.Add(lblTitle);
            Controls.Add(panelSummary);
            Controls.Add(btnConfirm);
            Controls.Add(btnBack);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "SummaryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Booking Summary";
            Load += SummaryForm_Load;
            panelSummary.ResumeLayout(false);
            panelSummary.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
