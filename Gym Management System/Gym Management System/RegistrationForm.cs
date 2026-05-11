using System;
using System.Windows.Forms;
using Gym_Management_System.Database;

namespace Gym_Management_System
{
    public partial class RegistrationForm : Form
    {
        public RegistrationForm()
        {
            InitializeComponent();
            StyleControls();
        }

        private void StyleControls()
        {
            // Style buttons
            btnRegister.BackColor = Color.FromArgb(102, 51, 153);
            btnRegister.ForeColor = Color.White;
            btnRegister.MouseEnter += (s, e) => btnRegister.BackColor = Color.FromArgb(80, 35, 120);
            btnRegister.MouseLeave += (s, e) => btnRegister.BackColor = Color.FromArgb(102, 51, 153);

            btnCancel.BackColor = Color.FromArgb(200, 200, 200);
            btnCancel.ForeColor = Color.FromArgb(60, 60, 60);
            btnCancel.MouseEnter += (s, e) => btnCancel.BackColor = Color.FromArgb(220, 220, 220);
            btnCancel.MouseLeave += (s, e) => btnCancel.BackColor = Color.FromArgb(200, 200, 200);
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (!ValidateInputs())
                return;

            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string phoneNumber = txtPhone.Text.Trim();

            // Check if email already exists
            if (DatabaseManager.GetMemberInfo(email) != null)
            {
                MessageBox.Show("This email is already registered. Please use a different email.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            // Add member to database
            string query = $@"
                INSERT INTO Members (Email, Password, FirstName, LastName, PhoneNumber, MembershipPlan, MembershipStatus) 
                VALUES ('{email}', '{password}', '{firstName}', '{lastName}', '{phoneNumber}', 'Basic', 'Active')
            ";

            if (DatabaseManager.ExecuteNonQuery(query))
            {
                MessageBox.Show("Registration successful! You can now login with your credentials.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Registration failed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInputs()
        {
            // Check email
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please enter an email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            if (!IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            // Check password
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter a password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            // Check password confirmation
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return false;
            }

            // Check first name
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Please enter your first name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
