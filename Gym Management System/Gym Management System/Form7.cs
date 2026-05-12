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
    public partial class Form7 : Form
    {
        private DataTable? membersData;

        public Form7()
        {
            InitializeComponent();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            LoadMembers();
            StyleDataGrid();
        }

        private void LoadMembers()
        {
            try
            {
                membersData = DatabaseManager.ExecuteQuery(@"
                    SELECT 
                        FirstName || ' ' || LastName AS Name,
                        Email,
                        PhoneNumber AS Phone,
                        MembershipPlan AS Plan,
                        MembershipStatus AS Status,
                        MemberId
                    FROM Members
                    ORDER BY FirstName ASC
                ");

                BindDataToGrid(membersData);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading members: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindDataToGrid(DataTable data)
        {
            try
            {
                dgvMembers.DataSource = null;
                dgvMembers.DataSource = data;

                // Style the status column
                foreach (DataGridViewRow row in dgvMembers.Rows)
                {
                    var statusCell = row.Cells["colStatus"];
                    if (statusCell.Value != null)
                    {
                        string? status = statusCell.Value.ToString();
                        if (status == "Active")
                        {
                            statusCell.Style.BackColor = Color.FromArgb(200, 255, 200);
                            statusCell.Style.ForeColor = Color.Green;
                        }
                        else if (status == "Expired")
                        {
                            statusCell.Style.BackColor = Color.FromArgb(255, 200, 200);
                            statusCell.Style.ForeColor = Color.Red;
                        }
                    }

                    // Style the plan column with background colors
                    var planCell = row.Cells["colPlan"];
                    if (planCell.Value != null)
                    {
                        string? plan = planCell.Value.ToString();
                        if (plan == "Premium")
                        {
                            planCell.Style.BackColor = Color.FromArgb(230, 200, 255);
                            planCell.Style.ForeColor = Color.Purple;
                        }
                        else if (plan == "Basic")
                        {
                            planCell.Style.BackColor = Color.FromArgb(200, 220, 255);
                            planCell.Style.ForeColor = Color.Blue;
                        }
                        else if (plan == "Standard")
                        {
                            planCell.Style.BackColor = Color.FromArgb(220, 220, 220);
                            planCell.Style.ForeColor = Color.DarkGray;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error binding data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StyleDataGrid()
        {
            dgvMembers.EnableHeadersVisualStyles = false;
            dgvMembers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(242, 242, 242);
            dgvMembers.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(100, 100, 100);
            dgvMembers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void TxtSearchMembers_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (membersData == null)
                    return;

                string searchTerm = txtSearchMembers.Text.ToLower();
                DataView dv = membersData.DefaultView;

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    dv.RowFilter = "";
                }
                else
                {
                    dv.RowFilter = $"Name LIKE '%{searchTerm}%' OR Email LIKE '%{searchTerm}%' OR Phone LIKE '%{searchTerm}%'";
                }

                BindDataToGrid(dv.ToTable());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching members: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvMembers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                    return;

                // Check if delete button (Actions column) was clicked
                if (e.ColumnIndex == dgvMembers.Columns["colActions"]?.Index)
                {
                    var row = dgvMembers.Rows[e.RowIndex];
                    string memberName = row.Cells["colName"].Value?.ToString() ?? "Unknown";

                    DialogResult result = MessageBox.Show(
                        $"Are you sure you want to delete {memberName}?",
                        "Delete Member",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (result == DialogResult.Yes)
                    {
                        object? memberId = row.Cells["MemberId"].Value;
                        if (memberId != null)
                        {
                            string deleteQuery = $"DELETE FROM Members WHERE MemberId = {memberId}";
                            if (DatabaseManager.ExecuteNonQuery(deleteQuery))
                            {
                                MessageBox.Show("Member deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadMembers();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting member: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddMember_Click(object sender, EventArgs e)
        {
            // Open add member dialog
            AddMemberDialog dialog = new AddMemberDialog();
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                // Refresh the members list
                LoadMembers();
            }
        }

        private void BtnManagePayments_Click(object sender, EventArgs e)
        {
            // Open payment management form
            PaymentManagementForm paymentForm = new PaymentManagementForm();
            paymentForm.Show();
            this.Hide();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            // Return to dashboard
            Form6 form6 = new Form6();
            form6.Show();
            this.Close();
        }
    }
}
