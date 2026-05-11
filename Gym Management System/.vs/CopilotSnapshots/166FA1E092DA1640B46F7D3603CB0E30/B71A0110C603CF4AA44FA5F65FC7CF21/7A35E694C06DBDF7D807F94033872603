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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
            LoadRecentMembers();
        }

        private void LoadDashboardData()
        {
            try
            {
                // Load total members count
                int totalMembers = DatabaseManager.GetTotalMembersCount();
                lblTotalMembersValue.Text = totalMembers.ToString();

                // Load active classes count (placeholder)
                lblActiveClassesValue.Text = "24";

                // Load monthly revenue (placeholder)
                lblMonthlyRevenueValue.Text = "$12,450";

                // Load growth percentage (placeholder)
                lblGrowthValue.Text = "+ 12%";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRecentMembers()
        {
            try
            {
                // Clear existing rows
                dgvRecentMembers.Rows.Clear();
                dgvRecentMembers.Columns.Clear();

                // Add columns
                dgvRecentMembers.Columns.Add("Name", "Name");
                dgvRecentMembers.Columns.Add("JoinDate", "Join Date");
                dgvRecentMembers.Columns.Add("Membership", "Membership");

                // Set column widths
                dgvRecentMembers.Columns[0].Width = 250;
                dgvRecentMembers.Columns[1].Width = 200;
                dgvRecentMembers.Columns[2].Width = 200;

                // Add sample data (you can replace this with actual database queries)
                dgvRecentMembers.Rows.Add("John Smith", "2 days ago", "Premium");
                dgvRecentMembers.Rows.Add("Sarah Johnson", "3 days ago", "Basic");
                dgvRecentMembers.Rows.Add("Mike Davis", "5 days ago", "Standard");

                // Style alternating rows
                for (int i = 0; i < dgvRecentMembers.Rows.Count; i++)
                {
                    if (i % 2 == 0)
                    {
                        dgvRecentMembers.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(242, 242, 242);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading recent members: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnMembers_Click(object sender, EventArgs e)
        {
            // Navigate to Members management form
            Form7 form7 = new Form7();
            form7.Show();
            this.Hide();
        }

        private void BtnClasses_Click(object sender, EventArgs e)
        {
            // Navigate to Classes management form
            Form8 form8 = new Form8();
            form8.Show();
            this.Hide();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Form1 form1 = new Form1();
                form1.Show();
                this.Close();
            }
        }
    }
}
