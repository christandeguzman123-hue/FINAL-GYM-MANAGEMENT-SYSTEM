namespace Gym_Management_System
{
    partial class AddMemberDialog
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblMembershipPlan;
        private ComboBox cmbMembershipPlan;
        private Label lblMembershipStatus;
        private ComboBox cmbMembershipStatus;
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
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblMembershipPlan = new Label();
            cmbMembershipPlan = new ComboBox();
            lblMembershipStatus = new Label();
            cmbMembershipStatus = new ComboBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(102, 51, 153);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(200, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add New Member";

            // lblFirstName
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 10F);
            lblFirstName.ForeColor = Color.FromArgb(50, 50, 50);
            lblFirstName.Location = new Point(20, 70);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(85, 19);
            lblFirstName.TabIndex = 1;
            lblFirstName.Text = "First Name *";

            // txtFirstName
            txtFirstName.BorderStyle = BorderStyle.FixedSingle;
            txtFirstName.Font = new Font("Segoe UI", 10F);
            txtFirstName.Location = new Point(20, 95);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(280, 25);
            txtFirstName.TabIndex = 2;

            // lblLastName
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 10F);
            lblLastName.ForeColor = Color.FromArgb(50, 50, 50);
            lblLastName.Location = new Point(320, 70);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(82, 19);
            lblLastName.TabIndex = 3;
            lblLastName.Text = "Last Name";

            // txtLastName
            txtLastName.BorderStyle = BorderStyle.FixedSingle;
            txtLastName.Font = new Font("Segoe UI", 10F);
            txtLastName.Location = new Point(320, 95);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(280, 25);
            txtLastName.TabIndex = 4;

            // lblEmail
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10F);
            lblEmail.ForeColor = Color.FromArgb(50, 50, 50);
            lblEmail.Location = new Point(20, 135);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(64, 19);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "Email *";

            // txtEmail
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(20, 160);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(280, 25);
            txtEmail.TabIndex = 6;

            // lblPhone
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 10F);
            lblPhone.ForeColor = Color.FromArgb(50, 50, 50);
            lblPhone.Location = new Point(320, 135);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(61, 19);
            lblPhone.TabIndex = 7;
            lblPhone.Text = "Phone";

            // txtPhone
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 10F);
            txtPhone.Location = new Point(320, 160);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(280, 25);
            txtPhone.TabIndex = 8;

            // lblPassword
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.ForeColor = Color.FromArgb(50, 50, 50);
            lblPassword.Location = new Point(20, 200);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(82, 19);
            lblPassword.TabIndex = 9;
            lblPassword.Text = "Password *";

            // txtPassword
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(20, 225);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(280, 25);
            txtPassword.TabIndex = 10;
            txtPassword.UseSystemPasswordChar = true;

            // lblMembershipPlan
            lblMembershipPlan.AutoSize = true;
            lblMembershipPlan.Font = new Font("Segoe UI", 10F);
            lblMembershipPlan.ForeColor = Color.FromArgb(50, 50, 50);
            lblMembershipPlan.Location = new Point(320, 200);
            lblMembershipPlan.Name = "lblMembershipPlan";
            lblMembershipPlan.Size = new Size(125, 19);
            lblMembershipPlan.TabIndex = 11;
            lblMembershipPlan.Text = "Membership Plan";

            // cmbMembershipPlan
            cmbMembershipPlan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMembershipPlan.Font = new Font("Segoe UI", 10F);
            cmbMembershipPlan.FormattingEnabled = true;
            cmbMembershipPlan.Location = new Point(320, 225);
            cmbMembershipPlan.Name = "cmbMembershipPlan";
            cmbMembershipPlan.Size = new Size(280, 27);
            cmbMembershipPlan.TabIndex = 12;

            // lblMembershipStatus
            lblMembershipStatus.AutoSize = true;
            lblMembershipStatus.Font = new Font("Segoe UI", 10F);
            lblMembershipStatus.ForeColor = Color.FromArgb(50, 50, 50);
            lblMembershipStatus.Location = new Point(20, 265);
            lblMembershipStatus.Name = "lblMembershipStatus";
            lblMembershipStatus.Size = new Size(131, 19);
            lblMembershipStatus.TabIndex = 13;
            lblMembershipStatus.Text = "Membership Status";

            // cmbMembershipStatus
            cmbMembershipStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMembershipStatus.Font = new Font("Segoe UI", 10F);
            cmbMembershipStatus.FormattingEnabled = true;
            cmbMembershipStatus.Location = new Point(20, 290);
            cmbMembershipStatus.Name = "cmbMembershipStatus";
            cmbMembershipStatus.Size = new Size(280, 27);
            cmbMembershipStatus.TabIndex = 14;

            // btnSave
            btnSave.BackColor = Color.FromArgb(102, 51, 153);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(320, 335);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 35);
            btnSave.TabIndex = 15;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;

            // btnCancel
            btnCancel.BackColor = Color.FromArgb(242, 242, 242);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = Color.FromArgb(100, 100, 100);
            btnCancel.Location = new Point(480, 335);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 35);
            btnCancel.TabIndex = 16;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;

            // AddMemberDialog
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(620, 390);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(cmbMembershipStatus);
            Controls.Add(lblMembershipStatus);
            Controls.Add(cmbMembershipPlan);
            Controls.Add(lblMembershipPlan);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtPhone);
            Controls.Add(lblPhone);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtLastName);
            Controls.Add(lblLastName);
            Controls.Add(txtFirstName);
            Controls.Add(lblFirstName);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddMemberDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Member";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
