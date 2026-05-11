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
    public partial class Form3 : Form
    {
        private class ClassItem
        {
            public string ClassName { get; set; }
            public string InstructorName { get; set; }
            public string Schedule { get; set; }
            public int SpotsAvailable { get; set; }
            public bool IsBooked { get; set; }
            public Color HeaderColor { get; set; }
        }

        public Form3()
        {
            InitializeComponent();
            LoadAvailableClasses();
        }

        private void LoadAvailableClasses()
        {
            flpClasses.Controls.Clear();

            List<ClassItem> classes = new List<ClassItem>
            {
                new ClassItem
                {
                    ClassName = "Morning Yoga",
                    InstructorName = "Jessica Lee",
                    Schedule = "Mon-Wed-Fri 7:00 AM",
                    SpotsAvailable = 2,
                    IsBooked = false,
                    HeaderColor = Color.FromArgb(0, 200, 83) // Green
                },
                new ClassItem
                {
                    ClassName = "HIIT Training",
                    InstructorName = "Mark Johnson",
                    Schedule = "Tue-Thu 6:00 PM",
                    SpotsAvailable = 0,
                    IsBooked = false,
                    HeaderColor = Color.FromArgb(66, 133, 244) // Blue
                },
                new ClassItem
                {
                    ClassName = "Spin Class",
                    InstructorName = "Sarah Davis",
                    Schedule = "Mon-Wed-Fri 5:30 PM",
                    SpotsAvailable = 3,
                    IsBooked = false,
                    HeaderColor = Color.FromArgb(103, 58, 183) // Purple
                },
                new ClassItem
                {
                    ClassName = "Boxing",
                    InstructorName = "Mike Roberts",
                    Schedule = "Tue-Thu 7:00 PM",
                    SpotsAvailable = 2,
                    IsBooked = false,
                    HeaderColor = Color.FromArgb(103, 58, 183) // Purple
                }
            };

            foreach (var classItem in classes)
            {
                Panel pnlClass = CreateClassCard(classItem);
                flpClasses.Controls.Add(pnlClass);
            }
        }

        private Panel CreateClassCard(ClassItem classItem)
        {
            Panel pnlCard = new Panel();
            pnlCard.Width = 280;
            pnlCard.Height = 220;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.BackColor = Color.White;
            pnlCard.Margin = new Padding(10);

            // Header Panel
            Panel pnlHeader = new Panel();
            pnlHeader.Width = pnlCard.Width;
            pnlHeader.Height = 70;
            pnlHeader.BackColor = classItem.HeaderColor;
            pnlHeader.Location = new Point(0, 0);

            Label lblClassName = new Label();
            lblClassName.Text = classItem.ClassName;
            lblClassName.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblClassName.ForeColor = Color.White;
            lblClassName.Location = new Point(10, 5);
            lblClassName.AutoSize = true;
            pnlHeader.Controls.Add(lblClassName);

            Label lblInstructor = new Label();
            lblInstructor.Text = classItem.InstructorName;
            lblInstructor.Font = new Font("Segoe UI", 9F);
            lblInstructor.ForeColor = Color.White;
            lblInstructor.Location = new Point(10, 30);
            lblInstructor.AutoSize = true;
            pnlHeader.Controls.Add(lblInstructor);

            // Checkmark icon for booked classes
            if (classItem.IsBooked)
            {
                Label lblCheck = new Label();
                lblCheck.Text = "✓";
                lblCheck.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
                lblCheck.ForeColor = Color.White;
                lblCheck.Location = new Point(pnlHeader.Width - 30, 15);
                lblCheck.Size = new Size(20, 30);
                pnlHeader.Controls.Add(lblCheck);
            }

            pnlCard.Controls.Add(pnlHeader);

            // Schedule
            Label lblScheduleLabel = new Label();
            lblScheduleLabel.Text = "🕐 " + classItem.Schedule;
            lblScheduleLabel.Font = new Font("Segoe UI", 8F);
            lblScheduleLabel.ForeColor = Color.FromArgb(100, 100, 100);
            lblScheduleLabel.Location = new Point(10, 85);
            lblScheduleLabel.AutoSize = true;
            pnlCard.Controls.Add(lblScheduleLabel);

            // Spots Available
            Label lblSpotsLabel = new Label();
            lblSpotsLabel.Text = "📍 Spots Available";
            lblSpotsLabel.Font = new Font("Segoe UI", 8F);
            lblSpotsLabel.ForeColor = Color.FromArgb(100, 100, 100);
            lblSpotsLabel.Location = new Point(10, 105);
            lblSpotsLabel.AutoSize = true;
            pnlCard.Controls.Add(lblSpotsLabel);

            Label lblSpots = new Label();
            lblSpots.Text = classItem.SpotsAvailable + " left";
            lblSpots.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblSpots.ForeColor = classItem.HeaderColor;
            lblSpots.Location = new Point(pnlCard.Width - 60, 105);
            lblSpots.AutoSize = true;
            pnlCard.Controls.Add(lblSpots);

            // Spots progress bar
            Panel pnlProgress = new Panel();
            pnlProgress.Width = pnlCard.Width - 20;
            pnlProgress.Height = 5;
            pnlProgress.BackColor = Color.FromArgb(230, 230, 230);
            pnlProgress.Location = new Point(10, 125);
            pnlCard.Controls.Add(pnlProgress);

            Panel pnlProgressFill = new Panel();
            pnlProgressFill.Height = 5;
            pnlProgressFill.BackColor = classItem.HeaderColor;
            pnlProgressFill.Width = (int)((classItem.SpotsAvailable / 5.0) * (pnlCard.Width - 20));
            pnlProgressFill.Location = new Point(0, 0);
            pnlProgress.Controls.Add(pnlProgressFill);

            // Action Button
            Button btnAction = new Button();
            btnAction.Width = pnlCard.Width - 20;
            btnAction.Height = 40;
            btnAction.Location = new Point(10, 165);
            btnAction.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAction.FlatStyle = FlatStyle.Flat;
            btnAction.FlatAppearance.BorderSize = 0;
            btnAction.Cursor = Cursors.Hand;

            if (classItem.SpotsAvailable == 0)
            {
                btnAction.Text = "Class Full";
                btnAction.BackColor = Color.FromArgb(220, 220, 220);
                btnAction.ForeColor = Color.FromArgb(100, 100, 100);
                btnAction.Enabled = false;
            }
            else if (classItem.IsBooked)
            {
                btnAction.Text = "Cancel Booking";
                btnAction.BackColor = Color.FromArgb(255, 200, 200);
                btnAction.ForeColor = Color.FromArgb(200, 0, 0);
                btnAction.Click += (s, e) => CancelBooking(classItem, btnAction);
            }
            else
            {
                btnAction.Text = "Book Class";
                btnAction.BackColor = classItem.HeaderColor;
                btnAction.ForeColor = Color.White;
                btnAction.Click += (s, e) => BookClass(classItem, btnAction);
            }

            pnlCard.Controls.Add(btnAction);

            return pnlCard;
        }

        private void BookClass(ClassItem classItem, Button btnAction)
        {
            if (MessageBox.Show($"Book {classItem.ClassName} with {classItem.InstructorName}?", "Confirm Booking", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                classItem.IsBooked = true;
                classItem.SpotsAvailable--;
                MessageBox.Show($"Successfully booked {classItem.ClassName}!", "Booking Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAvailableClasses();
            }
        }

        private void CancelBooking(ClassItem classItem, Button btnAction)
        {
            if (MessageBox.Show($"Cancel booking for {classItem.ClassName}?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                classItem.IsBooked = false;
                classItem.SpotsAvailable++;
                MessageBox.Show($"Booking for {classItem.ClassName} has been cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAvailableClasses();
            }
        }
    }
}
