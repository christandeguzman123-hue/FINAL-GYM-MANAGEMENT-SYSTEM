using System;
using System.Drawing;
using System.Windows.Forms;
using Gym_Management_System.Database;

namespace Gym_Management_System
{
    public partial class AddMemberDialog : Form
    {
        public AddMemberDialog()
        {
            InitializeComponent();
            this.Load += AddMemberDialog_Load;
        }

        private void AddMemberDialog_Load(object sender, EventArgs e)
        {
            // Populate membership plan dropdown
            cmbMembershipPlan.Items.Clear();
            cmbMembershipPlan.Items.Add("Basic");
            cmbMembershipPlan.Items.Add("Standard");
            cmbMembershipPlan.Items.Add("Premium");
            cmbMembershipPlan.SelectedIndex = 0;

            // Populate membership status dropdown
            cmbMembershipStatus.Items.Clear();
            cmbMembershipStatus.Items.Add("Active");
            cmbMembershipStatus.Items.Add("Inactive");
            cmbMembershipStatus.Items.Add("Expired");
            cmbMembershipStatus.SelectedIndex = 0;

            // Load existing members list
            LoadExistingMembers();
        }

        private void LoadExistingMembers()
        {
            try
            {
                // Create a panel to display existing members if it doesn't exist
                Panel pnlExistingMembers = new Panel();
                pnlExistingMembers.Location = new Point(20, 350);
                pnlExistingMembers.Size = new Size(440, 200);
                pnlExistingMembers.BorderStyle = BorderStyle.FixedSingle;
                pnlExistingMembers.BackColor = Color.FromArgb(242, 242, 242);

                Label lblExistingTitle = new Label();
                lblExistingTitle.Text = "Existing Members";
                lblExistingTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                lblExistingTitle.Location = new Point(10, 10);
                lblExistingTitle.AutoSize = true;
                pnlExistingMembers.Controls.Add(lblExistingTitle);

                // Create ListBox for members
                ListBox lstMembers = new ListBox();
                lstMembers.Location = new Point(10, 35);
                lstMembers.Size = new Size(420, 155);
                lstMembers.BorderStyle = BorderStyle.FixedSingle;
                lstMembers.Font = new Font("Segoe UI", 9F);

                try
                {
                    var membersData = DatabaseManager.ExecuteQuery(@"
                        SELECT FirstName || ' ' || LastName AS Name, Email, MembershipPlan 
                        FROM Members 
                        ORDER BY FirstName ASC
                    ");

                    if (membersData.Rows.Count > 0)
                    {
                        foreach (System.Data.DataRow row in membersData.Rows)
                        {
                            string memberInfo = $"{row["Name"]} ({row["Email"]}) - {row["MembershipPlan"]}";
                            lstMembers.Items.Add(memberInfo);
                        }
                    }
                    else
                    {
                        lstMembers.Items.Add("No members registered yet");
                    }
                }
                catch
                {
                    lstMembers.Items.Add("No members registered yet");
                }

                pnlExistingMembers.Controls.Add(lstMembers);
                this.Controls.Add(pnlExistingMembers);
            }
            catch (Exception ex)
            {
                // Silently fail if list cannot be added
                System.Diagnostics.Debug.WriteLine($"Error loading members list: {ex.Message}");
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                string firstName = txtFirstName.Text.Trim();
                string lastName = txtLastName.Text.Trim();
                string email = txtEmail.Text.Trim();
                string phone = txtPhone.Text.Trim();
                string password = txtPassword.Text;
                string membershipPlan = cmbMembershipPlan.SelectedItem.ToString();
                string membershipStatus = cmbMembershipStatus.SelectedItem.ToString();

                // Check if email already exists
                string checkQuery = $"SELECT COUNT(*) FROM Members WHERE Email = '{email}'";
                object result = DatabaseManager.ExecuteScalar(checkQuery);

                if (result != null && (long)result > 0)
                {
                    MessageBox.Show("A member with this email already exists.", "Email Already Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Add member to database
                string insertQuery = $@"
                    INSERT INTO Members (Email, Password, FirstName, LastName, PhoneNumber, MembershipPlan, MembershipStatus, JoinDate)
                    VALUES ('{email}', '{password}', '{firstName}', '{lastName}', '{phone}', '{membershipPlan}', '{membershipStatus}', datetime('now'))
                ";

                if (DatabaseManager.ExecuteNonQuery(insertQuery))
                {
                    MessageBox.Show($"Member '{firstName} {lastName}' added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to add member. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding member: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidateInputs()
        {
            // Validate First Name
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Please enter a first name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return false;
            }

            // Validate Email
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please enter an email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            // Validate Email Format
            try
            {
                var addr = new System.Net.Mail.MailAddress(txtEmail.Text);
                if (addr.Address != txtEmail.Text)
                {
                    MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return false;
                }
            }
            catch
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            // Validate Password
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

            return true;
        }
    }
}
