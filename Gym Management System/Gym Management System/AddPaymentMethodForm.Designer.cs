namespace Gym_Management_System
{
    partial class AddPaymentMethodForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblCardholderName;
        private TextBox txtCardholderName;
        private Label lblCardType;
        private ComboBox cmbCardType;
        private Label lblCardNumber;
        private TextBox txtCardNumber;
        private Label lblExpiry;
        private TextBox txtExpiryMonth;
        private Label lblSlash;
        private TextBox txtExpiryYear;
        private Label lblCVV;
        private TextBox txtCVV;
        private Button btnSave;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblCardholderName = new Label();
            txtCardholderName = new TextBox();
            lblCardType = new Label();
            cmbCardType = new ComboBox();
            lblCardNumber = new Label();
            txtCardNumber = new TextBox();
            lblExpiry = new Label();
            txtExpiryMonth = new TextBox();
            lblSlash = new Label();
            txtExpiryYear = new TextBox();
            lblCVV = new Label();
            txtCVV = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            lblTitle.Location = new System.Drawing.Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(250, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add Payment Method";

            // lblCardholderName
            lblCardholderName.AutoSize = true;
            lblCardholderName.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblCardholderName.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            lblCardholderName.Location = new System.Drawing.Point(20, 70);
            lblCardholderName.Name = "lblCardholderName";
            lblCardholderName.Size = new System.Drawing.Size(112, 15);
            lblCardholderName.TabIndex = 1;
            lblCardholderName.Text = "Cardholder Name";

            // txtCardholderName
            txtCardholderName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtCardholderName.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtCardholderName.Location = new System.Drawing.Point(20, 88);
            txtCardholderName.Name = "txtCardholderName";
            txtCardholderName.PlaceholderText = "John Doe";
            txtCardholderName.Size = new System.Drawing.Size(400, 25);
            txtCardholderName.TabIndex = 2;

            // lblCardType
            lblCardType.AutoSize = true;
            lblCardType.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblCardType.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            lblCardType.Location = new System.Drawing.Point(20, 125);
            lblCardType.Name = "lblCardType";
            lblCardType.Size = new System.Drawing.Size(64, 15);
            lblCardType.TabIndex = 3;
            lblCardType.Text = "Card Type";

            // cmbCardType
            cmbCardType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbCardType.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbCardType.FormattingEnabled = true;
            cmbCardType.Location = new System.Drawing.Point(20, 143);
            cmbCardType.Name = "cmbCardType";
            cmbCardType.Size = new System.Drawing.Size(400, 25);
            cmbCardType.TabIndex = 4;

            // lblCardNumber
            lblCardNumber.AutoSize = true;
            lblCardNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblCardNumber.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            lblCardNumber.Location = new System.Drawing.Point(20, 180);
            lblCardNumber.Name = "lblCardNumber";
            lblCardNumber.Size = new System.Drawing.Size(77, 15);
            lblCardNumber.TabIndex = 5;
            lblCardNumber.Text = "Card Number";

            // txtCardNumber
            txtCardNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtCardNumber.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtCardNumber.Location = new System.Drawing.Point(20, 198);
            txtCardNumber.Name = "txtCardNumber";
            txtCardNumber.PlaceholderText = "1234 5678 9012 3456";
            txtCardNumber.Size = new System.Drawing.Size(400, 25);
            txtCardNumber.TabIndex = 6;
            txtCardNumber.KeyPress += TxtCardNumber_KeyPress;

            // lblExpiry
            lblExpiry.AutoSize = true;
            lblExpiry.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblExpiry.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            lblExpiry.Location = new System.Drawing.Point(20, 235);
            lblExpiry.Name = "lblExpiry";
            lblExpiry.Size = new System.Drawing.Size(95, 15);
            lblExpiry.TabIndex = 7;
            lblExpiry.Text = "Expiry Date (MM/YY)";

            // txtExpiryMonth
            txtExpiryMonth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtExpiryMonth.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtExpiryMonth.Location = new System.Drawing.Point(20, 253);
            txtExpiryMonth.MaxLength = 2;
            txtExpiryMonth.Name = "txtExpiryMonth";
            txtExpiryMonth.PlaceholderText = "MM";
            txtExpiryMonth.Size = new System.Drawing.Size(60, 25);
            txtExpiryMonth.TabIndex = 8;
            txtExpiryMonth.KeyPress += TxtCardNumber_KeyPress;

            // lblSlash
            lblSlash.AutoSize = true;
            lblSlash.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblSlash.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            lblSlash.Location = new System.Drawing.Point(90, 255);
            lblSlash.Name = "lblSlash";
            lblSlash.Size = new System.Drawing.Size(15, 25);
            lblSlash.TabIndex = 9;
            lblSlash.Text = "/";

            // txtExpiryYear
            txtExpiryYear.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtExpiryYear.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtExpiryYear.Location = new System.Drawing.Point(110, 253);
            txtExpiryYear.MaxLength = 2;
            txtExpiryYear.Name = "txtExpiryYear";
            txtExpiryYear.PlaceholderText = "YY";
            txtExpiryYear.Size = new System.Drawing.Size(60, 25);
            txtExpiryYear.TabIndex = 10;
            txtExpiryYear.KeyPress += TxtCardNumber_KeyPress;

            // lblCVV
            lblCVV.AutoSize = true;
            lblCVV.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblCVV.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            lblCVV.Location = new System.Drawing.Point(200, 235);
            lblCVV.Name = "lblCVV";
            lblCVV.Size = new System.Drawing.Size(31, 15);
            lblCVV.TabIndex = 11;
            lblCVV.Text = "CVV";

            // txtCVV
            txtCVV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtCVV.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtCVV.Location = new System.Drawing.Point(200, 253);
            txtCVV.MaxLength = 4;
            txtCVV.Name = "txtCVV";
            txtCVV.PlaceholderText = "123";
            txtCVV.Size = new System.Drawing.Size(220, 25);
            txtCVV.TabIndex = 12;
            txtCVV.UseSystemPasswordChar = true;
            txtCVV.KeyPress += TxtCVV_KeyPress;

            // btnSave
            btnSave.BackColor = System.Drawing.Color.FromArgb(102, 51, 153);
            btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSave.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.Location = new System.Drawing.Point(20, 310);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(190, 40);
            btnSave.TabIndex = 13;
            btnSave.Text = "Add Payment Method";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;

            // btnCancel
            btnCancel.BackColor = System.Drawing.Color.FromArgb(200, 200, 200);
            btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnCancel.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            btnCancel.Location = new System.Drawing.Point(230, 310);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(190, 40);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;

            // AddPaymentMethodForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(450, 370);
            Controls.Add(lblTitle);
            Controls.Add(lblCardholderName);
            Controls.Add(txtCardholderName);
            Controls.Add(lblCardType);
            Controls.Add(cmbCardType);
            Controls.Add(lblCardNumber);
            Controls.Add(txtCardNumber);
            Controls.Add(lblExpiry);
            Controls.Add(txtExpiryMonth);
            Controls.Add(lblSlash);
            Controls.Add(txtExpiryYear);
            Controls.Add(lblCVV);
            Controls.Add(txtCVV);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddPaymentMethodForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Add Payment Method";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
