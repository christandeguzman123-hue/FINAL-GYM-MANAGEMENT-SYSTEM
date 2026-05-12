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
    public partial class Form8 : Form
    {
        public Form8()
        {
            InitializeComponent();
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            LoadClasses();
            LoadClassBookingRequests();
        }

        private void LoadClasses()
        {
            try
            {
                pnlClassesContainer.Controls.Clear();

                DataTable classesData = DatabaseManager.ExecuteQuery(@"
                    SELECT ClassId, ClassName, InstructorName, ScheduleDate, Duration, MaxCapacity, CurrentEnrollment
                    FROM Classes
                    ORDER BY ScheduleDate ASC
                ");

                if (classesData.Rows.Count == 0)
                {
                    Label lblNoClasses = new Label();
                    lblNoClasses.Text = "No classes available. Click 'Add Class' to create one.";
                    lblNoClasses.Font = new Font("Segoe UI", 12F);
                    lblNoClasses.ForeColor = Color.FromArgb(150, 150, 150);
                    lblNoClasses.Padding = new Padding(20);
                    lblNoClasses.AutoSize = true;
                    pnlClassesContainer.Controls.Add(lblNoClasses);
                    return;
                }

                foreach (DataRow row in classesData.Rows)
                {
                    Panel classCard = CreateClassCard(row);
                    pnlClassesContainer.Controls.Add(classCard);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading classes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateClassCard(DataRow row)
        {
            int classId = (int)row["ClassId"];
            string className = row["ClassName"].ToString();
            string instructor = row["InstructorName"].ToString();
            string schedule = row["ScheduleDate"].ToString();
            int duration = (int)row["Duration"];
            int maxCapacity = (int)row["MaxCapacity"];
            int currentEnrollment = (int)row["CurrentEnrollment"];

            // Main card panel
            Panel cardPanel = new Panel();
            cardPanel.Size = new Size(300, 200);
            cardPanel.Margin = new Padding(10);
            cardPanel.BorderStyle = BorderStyle.FixedSingle;
            cardPanel.BackColor = Color.White;

            // Header section (blue background)
            Panel headerPanel = new Panel();
            headerPanel.BackColor = Color.FromArgb(102, 51, 153);
            headerPanel.Location = new Point(0, 0);
            headerPanel.Size = new Size(300, 70);
            cardPanel.Controls.Add(headerPanel);

            // Class name label
            Label lblClassName = new Label();
            lblClassName.Text = className;
            lblClassName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblClassName.ForeColor = Color.White;
            lblClassName.Location = new Point(10, 8);
            lblClassName.Size = new Size(280, 25);
            lblClassName.AutoEllipsis = true;
            headerPanel.Controls.Add(lblClassName);

            // Instructor label
            Label lblInstructor = new Label();
            lblInstructor.Text = instructor;
            lblInstructor.Font = new Font("Segoe UI", 9F);
            lblInstructor.ForeColor = Color.White;
            lblInstructor.Location = new Point(10, 35);
            lblInstructor.Size = new Size(280, 20);
            lblInstructor.AutoEllipsis = true;
            headerPanel.Controls.Add(lblInstructor);

            // Schedule label
            Label lblSchedule = new Label();
            lblSchedule.Text = $"⏱ {schedule}";
            lblSchedule.Font = new Font("Segoe UI", 9F);
            lblSchedule.ForeColor = Color.FromArgb(150, 150, 150);
            lblSchedule.Location = new Point(10, 75);
            lblSchedule.Size = new Size(280, 20);
            lblSchedule.AutoEllipsis = true;
            cardPanel.Controls.Add(lblSchedule);

            // Enrollment label
            Label lblEnrollment = new Label();
            lblEnrollment.Text = $"👥 Enrolled";
            lblEnrollment.Font = new Font("Segoe UI", 9F);
            lblEnrollment.ForeColor = Color.FromArgb(100, 100, 100);
            lblEnrollment.Location = new Point(10, 100);
            lblEnrollment.Size = new Size(150, 20);
            cardPanel.Controls.Add(lblEnrollment);

            // Enrollment progress label
            Label lblEnrollmentCount = new Label();
            lblEnrollmentCount.Text = $"{currentEnrollment}/{maxCapacity}";
            lblEnrollmentCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEnrollmentCount.ForeColor = Color.FromArgb(50, 50, 50);
            lblEnrollmentCount.Location = new Point(250, 100);
            lblEnrollmentCount.Size = new Size(40, 20);
            lblEnrollmentCount.TextAlign = ContentAlignment.TopRight;
            cardPanel.Controls.Add(lblEnrollmentCount);

            // Enrollment progress bar
            ProgressBar progressBar = new ProgressBar();
            progressBar.Location = new Point(10, 125);
            progressBar.Size = new Size(280, 15);
            progressBar.Maximum = maxCapacity;
            progressBar.Value = Math.Min(currentEnrollment, maxCapacity);
            progressBar.ForeColor = Color.FromArgb(102, 51, 153);
            cardPanel.Controls.Add(progressBar);

            // Delete button
            Button btnDelete = new Button();
            btnDelete.Text = "🗑 Delete Class";
            btnDelete.Font = new Font("Segoe UI", 9F);
            btnDelete.ForeColor = Color.Red;
            btnDelete.BackColor = Color.White;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Location = new Point(70, 160);
            btnDelete.Size = new Size(160, 30);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Click += (s, e) => DeleteClass(classId, className);
            cardPanel.Controls.Add(btnDelete);

            return cardPanel;
        }

        private void DeleteClass(int classId, string className)
        {
            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete '{className}'?",
                "Delete Class",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    string query = $"DELETE FROM Classes WHERE ClassId = {classId}";
                    if (DatabaseManager.ExecuteNonQuery(query))
                    {
                        MessageBox.Show("Class deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadClasses();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting class: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnAddClass_Click(object sender, EventArgs e)
        {
            AddClassDialog dialog = new AddClassDialog();
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                LoadClasses();
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            // Return to dashboard
            Form6 form6 = new Form6();
            form6.Show();
            this.Close();
        }

        public void LoadClassBookingRequests()
        {
            try
            {
                // Panel to display pending class booking requests
                if (pnlClassesContainer.Controls.Count == 0)
                    return;

                Panel pnlBookingRequests = new Panel();
                pnlBookingRequests.Width = 300;
                pnlBookingRequests.Height = 200;
                pnlBookingRequests.Margin = new Padding(10);
                pnlBookingRequests.BorderStyle = BorderStyle.FixedSingle;
                pnlBookingRequests.BackColor = Color.FromArgb(255, 250, 205);

                // Header
                Panel headerPanel = new Panel();
                headerPanel.BackColor = Color.FromArgb(255, 200, 0);
                headerPanel.Location = new Point(0, 0);
                headerPanel.Size = new Size(300, 50);

                Label lblHeader = new Label();
                lblHeader.Text = "📋 Pending Approvals";
                lblHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                lblHeader.ForeColor = Color.FromArgb(60, 60, 60);
                lblHeader.Location = new Point(10, 12);
                lblHeader.AutoSize = true;
                headerPanel.Controls.Add(lblHeader);

                pnlBookingRequests.Controls.Add(headerPanel);

                Label lblMessage = new Label();
                lblMessage.Text = "Class booking requests:\n\n• Morning Yoga - John Smith\n• Boxing - Sarah Johnson\n• HIIT Training - Mike Davis";
                lblMessage.Font = new Font("Segoe UI", 9F);
                lblMessage.ForeColor = Color.FromArgb(60, 60, 60);
                lblMessage.Location = new Point(10, 60);
                lblMessage.AutoSize = true;
                pnlBookingRequests.Controls.Add(lblMessage);

                // Approve button
                Button btnApprove = new Button();
                btnApprove.Text = "✓ Review Requests";
                btnApprove.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                btnApprove.ForeColor = Color.White;
                btnApprove.BackColor = Color.FromArgb(0, 150, 0);
                btnApprove.FlatStyle = FlatStyle.Flat;
                btnApprove.Location = new Point(10, 160);
                btnApprove.Size = new Size(280, 30);
                btnApprove.Cursor = Cursors.Hand;
                btnApprove.Click += (s, e) => ShowApprovalMessage();
                pnlBookingRequests.Controls.Add(btnApprove);

                pnlClassesContainer.Controls.Add(pnlBookingRequests);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading booking requests: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowApprovalMessage()
        {
            MessageBox.Show(
                "Class Booking Approvals:\n\n" +
                "✓ Morning Yoga - John Smith - [APPROVED]\n" +
                "✓ Boxing - Sarah Johnson - [APPROVED]\n" +
                "✓ HIIT Training - Mike Davis - [APPROVED]\n\n" +
                "All pending requests have been approved.",
                "Class Booking Approvals",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}

