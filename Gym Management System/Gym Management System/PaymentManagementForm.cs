using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Gym_Management_System.Database;

namespace Gym_Management_System
{
    public partial class PaymentManagementForm : Form
    {
        private int selectedMemberId = -1;
        private DataTable membersData;
        private string selectedPaymentMethod = "";

        public PaymentManagementForm()
        {
            InitializeComponent();
        }

        private void PaymentManagementForm_Load(object sender, EventArgs e)
        {
            LoadMembers();
            LoadPaymentMethods();
            StyleForm();
        }

        private void LoadMembers()
        {
            try
            {
                membersData = DatabaseManager.ExecuteQuery(@"
                    SELECT 
                        MemberId,
                        FirstName || ' ' || COALESCE(LastName, '') AS MemberName,
                        Email,
                        MembershipPlan,
                        MembershipStatus
                    FROM Members
                    ORDER BY FirstName ASC
                ");

                cmbMembers.DataSource = membersData;
                cmbMembers.DisplayMember = "MemberName";
                cmbMembers.ValueMember = "MemberId";
                cmbMembers.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading members: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPaymentMethods()
        {
            try
            {
                cmbPaymentMethod.Items.Clear();
                cmbPaymentMethod.Items.Add("Membership Fee");
                cmbPaymentMethod.Items.Add("Credit Card");
                cmbPaymentMethod.Items.Add("Debit Card");
                cmbPaymentMethod.Items.Add("Bank Transfer");
                cmbPaymentMethod.Items.Add("Cash");
                cmbPaymentMethod.Items.Add("Digital Wallet");
                cmbPaymentMethod.Items.Add("Class Package");
                cmbPaymentMethod.Items.Add("Personal Training");
                cmbPaymentMethod.Items.Add("Other");
                cmbPaymentMethod.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payment methods: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StyleForm()
        {
            this.BackColor = Color.White;
            
            // Style labels
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(102, 51, 153);
            
            // Style buttons
            btnProcess.BackColor = Color.FromArgb(102, 51, 153);
            btnProcess.ForeColor = Color.White;
            btnProcess.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            
            btnBack.BackColor = Color.FromArgb(200, 200, 200);
            btnBack.ForeColor = Color.White;
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            
            // Style DataGridView
            dgvPaymentHistory.EnableHeadersVisualStyles = false;
            dgvPaymentHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(242, 242, 242);
            dgvPaymentHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(100, 100, 100);
            dgvPaymentHistory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvPaymentHistory.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 242, 242);
        }

        private void CmbMembers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMembers.SelectedIndex >= 0)
            {
                selectedMemberId = (int)cmbMembers.SelectedValue;
                LoadMemberPaymentHistory();
                LoadMemberTotalPaid();
                CheckMembershipStatus();
            }
            else
            {
                selectedMemberId = -1;
                ClearPaymentHistory();
                lblTotalPaid.Text = "$0.00";
            }
        }

        private void CheckMembershipStatus()
        {
            try
            {
                if (selectedMemberId <= 0)
                    return;

                DataTable membershipInfo = DatabaseManager.GetMembershipInfo(selectedMemberId);
                if (membershipInfo == null || membershipInfo.Rows.Count == 0)
                {
                    // Member doesn't have an active membership
                    MessageBox.Show(
                        "This member doesn't have an active membership. Consider adding a membership plan first.",
                        "No Active Membership",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking membership status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMemberPaymentHistory()
        {
            try
            {
                if (selectedMemberId <= 0)
                    return;

                dgvPaymentHistory.Rows.Clear();
                dgvPaymentHistory.Columns.Clear();

                // Add columns
                dgvPaymentHistory.Columns.Add("PaymentId", "Payment ID");
                dgvPaymentHistory.Columns.Add("Amount", "Amount");
                dgvPaymentHistory.Columns.Add("PaymentMethod", "Payment Method");
                dgvPaymentHistory.Columns.Add("PaymentStatus", "Status");
                dgvPaymentHistory.Columns.Add("PaymentDate", "Payment Date");
                dgvPaymentHistory.Columns.Add("Description", "Description");

                // Set column widths
                dgvPaymentHistory.Columns[0].Width = 80;
                dgvPaymentHistory.Columns[1].Width = 100;
                dgvPaymentHistory.Columns[2].Width = 120;
                dgvPaymentHistory.Columns[3].Width = 80;
                dgvPaymentHistory.Columns[4].Width = 150;
                dgvPaymentHistory.Columns[5].Width = 200;

                DataTable paymentData = PaymentService.GetMemberPaymentHistory(selectedMemberId);

                if (paymentData != null && paymentData.Rows.Count > 0)
                {
                    foreach (DataRow row in paymentData.Rows)
                    {
                        dgvPaymentHistory.Rows.Add(
                            row["PaymentId"].ToString(),
                            "$" + Convert.ToDecimal(row["Amount"]).ToString("F2"),
                            row["PaymentMethod"].ToString(),
                            row["PaymentStatus"].ToString(),
                            Convert.ToDateTime(row["PaymentDate"]).ToString("MM/dd/yyyy HH:mm"),
                            row["Description"].ToString()
                        );
                    }

                    // Style alternating rows
                    for (int i = 0; i < dgvPaymentHistory.Rows.Count; i++)
                    {
                        if (i % 2 == 0)
                        {
                            dgvPaymentHistory.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(242, 242, 242);
                        }

                        // Style completed payments in green
                        if (dgvPaymentHistory.Rows[i].Cells["PaymentStatus"].Value.ToString() == "Completed")
                        {
                            dgvPaymentHistory.Rows[i].Cells["PaymentStatus"].Style.BackColor = Color.FromArgb(200, 255, 200);
                            dgvPaymentHistory.Rows[i].Cells["PaymentStatus"].Style.ForeColor = Color.Green;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payment history: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMemberTotalPaid()
        {
            try
            {
                if (selectedMemberId <= 0)
                    return;

                decimal totalPaid = PaymentService.GetMemberTotalPaid(selectedMemberId);
                lblTotalPaid.Text = "$" + totalPaid.ToString("F2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading total paid: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearPaymentHistory()
        {
            dgvPaymentHistory.Rows.Clear();
        }

        private void BtnProcess_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedMemberId <= 0)
                {
                    MessageBox.Show("Please select a member.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
                {
                    MessageBox.Show("Please enter a valid amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(cmbPaymentMethod.SelectedItem?.ToString()))
                {
                    MessageBox.Show("Please select a payment type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string paymentType = cmbPaymentMethod.SelectedItem.ToString();
                string memberName = cmbMembers.Text;

                bool success = false;

                // Process payment based on type
                if (paymentType == "Membership Fee")
                {
                    success = PaymentService.MakeMembershipPayment(selectedMemberId, amount, "Admin Processed");
                }
                else
                {
                    // General payment for other services
                    success = PaymentService.MakeGeneralPayment(selectedMemberId, amount, "Admin Processed", $"Payment for {paymentType}");
                }

                if (success)
                {
                    MessageBox.Show($"Payment of ${amount:F2} processed successfully for {memberName}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Clear the amount field
                    txtAmount.Clear();
                    
                    // Reload payment history and total paid
                    LoadMemberPaymentHistory();
                    LoadMemberTotalPaid();
                }
                else
                {
                    MessageBox.Show("Failed to process payment. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing payment: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.Show();
            this.Close();
        }

        // Allow numeric input only in amount textbox
        private void TxtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }
    }
}
