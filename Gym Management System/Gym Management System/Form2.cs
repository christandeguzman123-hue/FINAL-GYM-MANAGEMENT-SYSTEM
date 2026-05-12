using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Gym_Management_System
{
    public partial class Form2 : Form
    {
        private string memberName;

        public Form2(string name = "John Smith")
        {
            InitializeComponent();
            memberName = name;
            lblMemberName.Text = name;
            PopulateUpcomingClasses();
            PopulateMembershipStatus();
        }

        private void PopulateUpcomingClasses()
        {
            pnlUpcomingClasses.Controls.Clear();

            string[][] classes = new string[][]
            {
                new string[] { "Morning Yoga", "Jessica Lee", "Today, 7:00 AM" },
                new string[] { "HIIT Training", "Mark Johnson", "Tomorrow, 6:00 PM" },
                new string[] { "Spin Class", "Sarah Davis", "Wed, 5:30 PM" }
            };

            int yOffset = 20;
            foreach (var classItem in classes)
            {
                Label lblClassName = new Label();
                lblClassName.Text = classItem[0];
                lblClassName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                lblClassName.ForeColor = Color.FromArgb(40, 40, 40);
                lblClassName.Location = new Point(15, yOffset);
                lblClassName.AutoSize = true;
                pnlUpcomingClasses.Controls.Add(lblClassName);

                Label lblInstructor = new Label();
                lblInstructor.Text = $"with {classItem[1]}";
                lblInstructor.Font = new Font("Segoe UI", 8F);
                lblInstructor.ForeColor = Color.FromArgb(150, 150, 150);
                lblInstructor.Location = new Point(15, yOffset + 20);
                lblInstructor.AutoSize = true;
                pnlUpcomingClasses.Controls.Add(lblInstructor);

                Label lblTime = new Label();
                lblTime.Text = classItem[2];
                lblTime.Font = new Font("Segoe UI", 8F);
                lblTime.ForeColor = Color.FromArgb(102, 51, 153);
                lblTime.Location = new Point(300, yOffset + 5);
                lblTime.AutoSize = true;
                pnlUpcomingClasses.Controls.Add(lblTime);

                Label lblSeparator = new Label();
                lblSeparator.BorderStyle = BorderStyle.Fixed3D;
                lblSeparator.Location = new Point(15, yOffset + 45);
                lblSeparator.Size = new Size(400, 1);
                pnlUpcomingClasses.Controls.Add(lblSeparator);

                yOffset += 70;
            }
        }

        private void PopulateMembershipStatus()
        {
            pnlMembershipStatus.Controls.Clear();

            Label lblCurrentPlan = new Label();
            lblCurrentPlan.Text = "Current Plan";
            lblCurrentPlan.Font = new Font("Segoe UI", 9F);
            lblCurrentPlan.ForeColor = Color.FromArgb(200, 200, 200);
            lblCurrentPlan.Location = new Point(15, 15);
            lblCurrentPlan.AutoSize = true;
            pnlMembershipStatus.Controls.Add(lblCurrentPlan);

            Label lblPlanName = new Label();
            lblPlanName.Text = "Premium";
            lblPlanName.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblPlanName.ForeColor = Color.White;
            lblPlanName.Location = new Point(15, 35);
            lblPlanName.AutoSize = true;
            pnlMembershipStatus.Controls.Add(lblPlanName);

            Label lblValidUntil = new Label();
            lblValidUntil.Text = "Valid until Jan 15, 2025";
            lblValidUntil.Font = new Font("Segoe UI", 9F);
            lblValidUntil.ForeColor = Color.FromArgb(200, 200, 200);
            lblValidUntil.Location = new Point(15, 70);
            lblValidUntil.AutoSize = true;
            pnlMembershipStatus.Controls.Add(lblValidUntil);

            Label lblMonthlyFeeLabel = new Label();
            lblMonthlyFeeLabel.Text = "Monthly Fee";
            lblMonthlyFeeLabel.Font = new Font("Segoe UI", 9F);
            lblMonthlyFeeLabel.ForeColor = Color.FromArgb(200, 200, 200);
            lblMonthlyFeeLabel.Location = new Point(15, 110);
            lblMonthlyFeeLabel.AutoSize = true;
            pnlMembershipStatus.Controls.Add(lblMonthlyFeeLabel);

            Label lblMonthlyFee = new Label();
            lblMonthlyFee.Text = "$79.00";
            lblMonthlyFee.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMonthlyFee.ForeColor = Color.White;
            lblMonthlyFee.Location = new Point(350, 110);
            lblMonthlyFee.AutoSize = true;
            pnlMembershipStatus.Controls.Add(lblMonthlyFee);

            Label lblStatusLabel = new Label();
            lblStatusLabel.Text = "Status";
            lblStatusLabel.Font = new Font("Segoe UI", 9F);
            lblStatusLabel.ForeColor = Color.FromArgb(200, 200, 200);
            lblStatusLabel.Location = new Point(15, 150);
            lblStatusLabel.AutoSize = true;
            pnlMembershipStatus.Controls.Add(lblStatusLabel);

            Label lblStatus = new Label();
            lblStatus.Text = "Active";
            lblStatus.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(100, 255, 100);
            lblStatus.Location = new Point(350, 150);
            lblStatus.AutoSize = true;
            pnlMembershipStatus.Controls.Add(lblStatus);
        }

        private void BtnDashboard_Click(object sender, EventArgs e)
        {
            btnDashboard.ForeColor = Color.White;
            btnBookClass.ForeColor = Color.FromArgb(200, 200, 200);
            btnMyMembership.ForeColor = Color.FromArgb(200, 200, 200);
        }

        private void BtnBookClass_Click(object sender, EventArgs e)
        {
            btnDashboard.ForeColor = Color.FromArgb(200, 200, 200);
            btnBookClass.ForeColor = Color.White;
            btnMyMembership.ForeColor = Color.FromArgb(200, 200, 200);
            ShowBookClassSection();
        }

        private void BtnMyMembership_Click(object sender, EventArgs e)
        {
            btnDashboard.ForeColor = Color.FromArgb(200, 200, 200);
            btnBookClass.ForeColor = Color.FromArgb(200, 200, 200);
            btnMyMembership.ForeColor = Color.White;
            btnPaymentMethod.ForeColor = Color.FromArgb(200, 200, 200);

            // Open Form5 for membership management
            Form5 form5 = new Form5();
            form5.ShowDialog(this);
        }

        private void BtnPaymentMethod_Click(object sender, EventArgs e)
        {
            btnDashboard.ForeColor = Color.FromArgb(200, 200, 200);
            btnBookClass.ForeColor = Color.FromArgb(200, 200, 200);
            btnMyMembership.ForeColor = Color.FromArgb(200, 200, 200);
            btnPaymentMethod.ForeColor = Color.White;

            // Open Form4 for payment method management
            Form4 form4 = new Form4();
            form4.ShowDialog(this);
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                Form1 form1 = new Form1();
                form1.Show();
                this.Close();
            }
        }

        private Dictionary<string, bool> classBookingStatus = new Dictionary<string, bool>();

        private void ShowBookClassSection()
        {
            // Hide dashboard elements
            pnlClassesThisWeek.Visible = false;
            pnlTotalHours.Visible = false;
            pnlCurrentStreak.Visible = false;
            lblUpcomingClasses.Visible = false;
            pnlUpcomingClasses.Visible = false;
            lblMembershipStatus.Visible = false;
            pnlMembershipStatus.Visible = false;
            lblWelcome.Visible = false;
            lblSubtitle.Visible = false;

            // Create Book Classes title and subtitle
            pnlMainContent.Controls.Clear();

            Label lblBookTitle = new Label();
            lblBookTitle.Text = "Book a Class";
            lblBookTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBookTitle.ForeColor = Color.FromArgb(40, 40, 40);
            lblBookTitle.Location = new Point(20, 20);
            lblBookTitle.AutoSize = true;
            pnlMainContent.Controls.Add(lblBookTitle);

            Label lblBookSubtitle = new Label();
            lblBookSubtitle.Text = "Browse and book available fitness classes";
            lblBookSubtitle.Font = new Font("Segoe UI", 10F);
            lblBookSubtitle.ForeColor = Color.FromArgb(100, 100, 100);
            lblBookSubtitle.Location = new Point(20, 60);
            lblBookSubtitle.AutoSize = true;
            pnlMainContent.Controls.Add(lblBookSubtitle);

            // Create FlowLayoutPanel for classes
            FlowLayoutPanel flpClasses = new FlowLayoutPanel();
            flpClasses.Location = new Point(20, 90);
            flpClasses.Size = new Size(pnlMainContent.Width - 40, pnlMainContent.Height - 100);
            flpClasses.AutoScroll = true;
            flpClasses.WrapContents = true;
            pnlMainContent.Controls.Add(flpClasses);

            // Sample classes data
            var classes = new[]
            {
                new { ClassName = "Morning Yoga", Instructor = "Jessica Lee", Schedule = "Mon-Wed-Fri 7:00 AM", Spots = 2, Color = Color.FromArgb(0, 200, 83) },
                new { ClassName = "HIIT Training", Instructor = "Mark Johnson", Schedule = "Tue-Thu 6:00 PM", Spots = 0, Color = Color.FromArgb(66, 133, 244) },
                new { ClassName = "Spin Class", Instructor = "Sarah Davis", Schedule = "Mon-Wed-Fri 5:30 PM", Spots = 3, Color = Color.FromArgb(103, 58, 183) },
                new { ClassName = "Boxing", Instructor = "Mike Roberts", Schedule = "Tue-Thu 7:00 PM", Spots = 2, Color = Color.FromArgb(103, 58, 183) }
            };

            foreach (var classItem in classes)
            {
                Panel pnlCard = CreateBookClassCard(classItem.ClassName, classItem.Instructor, classItem.Schedule, classItem.Spots, classItem.Color);
                flpClasses.Controls.Add(pnlCard);
            }
        }

        private Panel CreateBookClassCard(string className, string instructor, string schedule, int spots, Color headerColor)
        {
            Panel pnlCard = new Panel();
            pnlCard.Width = 280;
            pnlCard.Height = 220;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.BackColor = Color.White;
            pnlCard.Margin = new Padding(10);

            // Header
            Panel pnlHeader = new Panel();
            pnlHeader.Width = pnlCard.Width;
            pnlHeader.Height = 70;
            pnlHeader.BackColor = headerColor;
            pnlHeader.Location = new Point(0, 0);

            Label lblClassName = new Label();
            lblClassName.Text = className;
            lblClassName.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblClassName.ForeColor = Color.White;
            lblClassName.Location = new Point(10, 5);
            lblClassName.AutoSize = true;
            pnlHeader.Controls.Add(lblClassName);

            Label lblInstructor = new Label();
            lblInstructor.Text = instructor;
            lblInstructor.Font = new Font("Segoe UI", 9F);
            lblInstructor.ForeColor = Color.White;
            lblInstructor.Location = new Point(10, 30);
            lblInstructor.AutoSize = true;
            pnlHeader.Controls.Add(lblInstructor);

            pnlCard.Controls.Add(pnlHeader);

            // Schedule
            Label lblSchedule = new Label();
            lblSchedule.Text = "🕐 " + schedule;
            lblSchedule.Font = new Font("Segoe UI", 8F);
            lblSchedule.ForeColor = Color.FromArgb(100, 100, 100);
            lblSchedule.Location = new Point(10, 85);
            lblSchedule.AutoSize = true;
            pnlCard.Controls.Add(lblSchedule);

            // Spots
            Label lblSpotsLabel = new Label();
            lblSpotsLabel.Text = "📍 Spots Available";
            lblSpotsLabel.Font = new Font("Segoe UI", 8F);
            lblSpotsLabel.ForeColor = Color.FromArgb(100, 100, 100);
            lblSpotsLabel.Location = new Point(10, 105);
            lblSpotsLabel.AutoSize = true;
            pnlCard.Controls.Add(lblSpotsLabel);

            Label lblSpots = new Label();
            lblSpots.Text = spots + " left";
            lblSpots.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblSpots.ForeColor = headerColor;
            lblSpots.Location = new Point(pnlCard.Width - 60, 105);
            lblSpots.AutoSize = true;
            pnlCard.Controls.Add(lblSpots);

            // Progress bar
            Panel pnlProgress = new Panel();
            pnlProgress.Width = pnlCard.Width - 20;
            pnlProgress.Height = 5;
            pnlProgress.BackColor = Color.FromArgb(230, 230, 230);
            pnlProgress.Location = new Point(10, 125);
            pnlCard.Controls.Add(pnlProgress);

            Panel pnlProgressFill = new Panel();
            pnlProgressFill.Height = 5;
            pnlProgressFill.BackColor = headerColor;
            pnlProgressFill.Width = (int)((spots / 5.0) * (pnlCard.Width - 20));
            pnlProgressFill.Location = new Point(0, 0);
            pnlProgress.Controls.Add(pnlProgressFill);

            // Button
            Button btnBook = new Button();
            btnBook.Width = pnlCard.Width - 20;
            btnBook.Height = 40;
            btnBook.Location = new Point(10, 165);
            btnBook.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBook.FlatStyle = FlatStyle.Flat;
            btnBook.FlatAppearance.BorderSize = 0;
            btnBook.Cursor = Cursors.Hand;

            // Check if class is booked by this member
            bool isBooked = classBookingStatus.ContainsKey(className) && classBookingStatus[className];

            if (spots == 0 && !isBooked)
            {
                btnBook.Text = "Class Full";
                btnBook.BackColor = Color.FromArgb(220, 220, 220);
                btnBook.ForeColor = Color.FromArgb(100, 100, 100);
                btnBook.Enabled = false;
            }
            else if (isBooked)
            {
                btnBook.Text = "Cancel Booking";
                btnBook.BackColor = Color.FromArgb(255, 200, 200);
                btnBook.ForeColor = Color.FromArgb(200, 0, 0);
                btnBook.Click += (s, e) => CancelBooking(className);
            }
            else
            {
                btnBook.Text = "Book Class";
                btnBook.BackColor = headerColor;
                btnBook.ForeColor = Color.White;
                btnBook.Click += (s, e) => BookClass(className, instructor);
            }

            pnlCard.Controls.Add(btnBook);

            return pnlCard;
        }

        private void BookClass(string className, string instructor)
        {
            if (MessageBox.Show($"Book {className} with {instructor}?", "Confirm Booking", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                classBookingStatus[className] = true;
                MessageBox.Show($"Successfully booked {className}!", "Booking Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowBookClassSection();
            }
        }

        private void CancelBooking(string className)
        {
            if (MessageBox.Show($"Cancel booking for {className}?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                classBookingStatus[className] = false;
                MessageBox.Show($"Booking for {className} has been cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowBookClassSection();
            }
        }
    }
}

