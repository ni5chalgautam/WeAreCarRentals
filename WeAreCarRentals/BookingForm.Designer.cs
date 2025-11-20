namespace WeAreCars
{
    partial class BookingForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.CheckBox chkLicense;
        private System.Windows.Forms.Label lblFirstName, lblSurname, lblAddress, lblAge, lblDays, lblCarType, lblFuelType;
        private System.Windows.Forms.TextBox txtFirstName, txtSurname, txtAddress;
        private System.Windows.Forms.NumericUpDown numAge, numDays;
        private System.Windows.Forms.ComboBox cmbCarType, cmbFuelType;
        private System.Windows.Forms.CheckBox chkUnlimited, chkBreakdown;
        private System.Windows.Forms.Button btnSubmit, btnCancel;
        private System.Windows.Forms.ErrorProvider errorProvider;

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            errorProvider = new ErrorProvider(components);
            lblTitle = new Label();
            chkLicense = new CheckBox();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblSurname = new Label();
            txtSurname = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblAge = new Label();
            numAge = new NumericUpDown();
            lblDays = new Label();
            numDays = new NumericUpDown();
            lblCarType = new Label();
            cmbCarType = new ComboBox();
            lblFuelType = new Label();
            cmbFuelType = new ComboBox();
            chkUnlimited = new CheckBox();
            chkBreakdown = new CheckBox();
            btnSubmit = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAge).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDays).BeginInit();
            SuspendLayout();
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkSlateGray;
            lblTitle.Location = new Point(100, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(272, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Car Booking Form";
            // 
            // chkLicense
            // 
            chkLicense.AutoSize = true;
            chkLicense.Font = new Font("Segoe UI", 10F);
            chkLicense.Location = new Point(30, 70);
            chkLicense.Name = "chkLicense";
            chkLicense.Size = new Size(245, 27);
            chkLicense.TabIndex = 1;
            chkLicense.Text = "I have a valid driving license";
            chkLicense.CheckedChanged += chkLicense_CheckedChanged;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(30, 110);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(83, 20);
            lblFirstName.TabIndex = 2;
            lblFirstName.Text = "First Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 10F);
            txtFirstName.Location = new Point(150, 105);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.PlaceholderText = "Enter your first name";
            txtFirstName.Size = new Size(250, 30);
            txtFirstName.TabIndex = 3;
            // 
            // lblSurname
            // 
            lblSurname.AutoSize = true;
            lblSurname.Location = new Point(30, 150);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(70, 20);
            lblSurname.TabIndex = 4;
            lblSurname.Text = "Surname:";
            // 
            // txtSurname
            // 
            txtSurname.Font = new Font("Segoe UI", 10F);
            txtSurname.Location = new Point(150, 145);
            txtSurname.Name = "txtSurname";
            txtSurname.PlaceholderText = "Enter your surname";
            txtSurname.Size = new Size(250, 30);
            txtSurname.TabIndex = 5;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(30, 190);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(65, 20);
            lblAddress.TabIndex = 6;
            lblAddress.Text = "Address:";
            // 
            // txtAddress
            // 
            txtAddress.Font = new Font("Segoe UI", 10F);
            txtAddress.Location = new Point(150, 185);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "Enter your address";
            txtAddress.Size = new Size(250, 60);
            txtAddress.TabIndex = 7;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(30, 260);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(39, 20);
            lblAge.TabIndex = 8;
            lblAge.Text = "Age:";
            // 
            // numAge
            // 
            numAge.Font = new Font("Segoe UI", 10F);
            numAge.Location = new Point(150, 255);
            numAge.Minimum = new decimal(new int[] { 18, 0, 0, 0 });
            numAge.Name = "numAge";
            numAge.Size = new Size(80, 30);
            numAge.TabIndex = 9;
            numAge.Value = new decimal(new int[] { 18, 0, 0, 0 });
            // 
            // lblDays
            // 
            lblDays.AutoSize = true;
            lblDays.Location = new Point(30, 300);
            lblDays.Name = "lblDays";
            lblDays.Size = new Size(44, 20);
            lblDays.TabIndex = 10;
            lblDays.Text = "Days:";
            // 
            // numDays
            // 
            numDays.Font = new Font("Segoe UI", 10F);
            numDays.Location = new Point(150, 295);
            numDays.Maximum = new decimal(new int[] { 28, 0, 0, 0 });
            numDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDays.Name = "numDays";
            numDays.Size = new Size(80, 30);
            numDays.TabIndex = 11;
            numDays.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblCarType
            // 
            lblCarType.AutoSize = true;
            lblCarType.Location = new Point(30, 340);
            lblCarType.Name = "lblCarType";
            lblCarType.Size = new Size(69, 20);
            lblCarType.TabIndex = 12;
            lblCarType.Text = "Car Type:";
            // 
            // cmbCarType
            // 
            cmbCarType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCarType.Font = new Font("Segoe UI", 10F);
            cmbCarType.Items.AddRange(new object[] { "City Car", "Family Car", "Sports Car", "SUV" });
            cmbCarType.Location = new Point(150, 335);
            cmbCarType.Name = "cmbCarType";
            cmbCarType.Size = new Size(250, 31);
            cmbCarType.TabIndex = 13;
            // 
            // lblFuelType
            // 
            lblFuelType.AutoSize = true;
            lblFuelType.Location = new Point(30, 380);
            lblFuelType.Name = "lblFuelType";
            lblFuelType.Size = new Size(74, 20);
            lblFuelType.TabIndex = 14;
            lblFuelType.Text = "Fuel Type:";
            // 
            // cmbFuelType
            // 
            cmbFuelType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFuelType.Font = new Font("Segoe UI", 10F);
            cmbFuelType.Items.AddRange(new object[] { "Petrol", "Diesel", "Hybrid", "Full Electric" });
            cmbFuelType.Location = new Point(150, 375);
            cmbFuelType.Name = "cmbFuelType";
            cmbFuelType.Size = new Size(250, 31);
            cmbFuelType.TabIndex = 15;
            // 
            // chkUnlimited
            // 
            chkUnlimited.AutoSize = true;
            chkUnlimited.Font = new Font("Segoe UI", 10F);
            chkUnlimited.Location = new Point(30, 420);
            chkUnlimited.Name = "chkUnlimited";
            chkUnlimited.Size = new Size(171, 27);
            chkUnlimited.TabIndex = 16;
            chkUnlimited.Text = "Unlimited Mileage";
            // 
            // chkBreakdown
            // 
            chkBreakdown.AutoSize = true;
            chkBreakdown.Font = new Font("Segoe UI", 10F);
            chkBreakdown.Location = new Point(30, 450);
            chkBreakdown.Name = "chkBreakdown";
            chkBreakdown.Size = new Size(165, 27);
            chkBreakdown.TabIndex = 17;
            chkBreakdown.Text = "Breakdown Cover";
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.ForestGreen;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Location = new Point(150, 500);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(100, 37);
            btnSubmit.TabIndex = 18;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.IndianRed;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(270, 500);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 37);
            btnCancel.TabIndex = 19;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // BookingForm
            // 
            BackColor = Color.LightSkyBlue;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(450, 580);
            Controls.Add(lblTitle);
            Controls.Add(chkLicense);
            Controls.Add(lblFirstName);
            Controls.Add(txtFirstName);
            Controls.Add(lblSurname);
            Controls.Add(txtSurname);
            Controls.Add(lblAddress);
            Controls.Add(txtAddress);
            Controls.Add(lblAge);
            Controls.Add(numAge);
            Controls.Add(lblDays);
            Controls.Add(numDays);
            Controls.Add(lblCarType);
            Controls.Add(cmbCarType);
            Controls.Add(lblFuelType);
            Controls.Add(cmbFuelType);
            Controls.Add(chkUnlimited);
            Controls.Add(chkBreakdown);
            Controls.Add(btnSubmit);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "BookingForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Car Booking Form";
            Load += BookingForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAge).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDays).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
