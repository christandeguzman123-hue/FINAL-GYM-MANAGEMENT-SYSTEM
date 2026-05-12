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
    public partial class AddClassDialog : Form
    {
        public AddClassDialog()
        {
            InitializeComponent();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(txtClassName.Text) || 
                    string.IsNullOrWhiteSpace(txtInstructor.Text) ||
                    string.IsNullOrWhiteSpace(txtSchedule.Text) ||
                    string.IsNullOrWhiteSpace(txtTime.Text) ||
                    string.IsNullOrWhiteSpace(txtDuration.Text) ||
                    string.IsNullOrWhiteSpace(txtCapacity.Text))
                {
                    MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validate numeric fields
                if (!int.TryParse(txtDuration.Text, out int duration) || duration <= 0)
                {
                    MessageBox.Show("Duration must be a positive number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtCapacity.Text, out int capacity) || capacity <= 0)
                {
                    MessageBox.Show("Capacity must be a positive number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Parse schedule date and time into a valid DateTime format
                string scheduleDateTime = ConvertScheduleToDateTime(txtSchedule.Text, txtTime.Text);
                if (scheduleDateTime == null)
                {
                    MessageBox.Show("Invalid schedule date or time format. Please use valid day and time.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Insert class into database
                string query = $@"
                    INSERT INTO Classes (ClassName, InstructorName, ScheduleDate, Duration, MaxCapacity, CurrentEnrollment, Description)
                    VALUES ('{EscapeQuotes(txtClassName.Text)}', '{EscapeQuotes(txtInstructor.Text)}', '{scheduleDateTime}', {duration}, {capacity}, 0, 'Class created')
                ";

                if (DatabaseManager.ExecuteNonQuery(query))
                {
                    MessageBox.Show("Class added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to add class.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private string EscapeQuotes(string input)
        {
            return input.Replace("'", "''");
        }

        private string? ConvertScheduleToDateTime(string dayOfWeek, string timeString)
        {
            try
            {
                // Map day names to DayOfWeek
                dayOfWeek = dayOfWeek.Trim().ToUpper();
                DayOfWeek targetDay = dayOfWeek switch
                {
                    "MON" or "MONDAY" => DayOfWeek.Monday,
                    "TUE" or "TUESDAY" => DayOfWeek.Tuesday,
                    "WED" or "WEDNESDAY" => DayOfWeek.Wednesday,
                    "THU" or "THURSDAY" => DayOfWeek.Thursday,
                    "FRI" or "FRIDAY" => DayOfWeek.Friday,
                    "SAT" or "SATURDAY" => DayOfWeek.Saturday,
                    "SUN" or "SUNDAY" => DayOfWeek.Sunday,
                    _ => throw new ArgumentException("Invalid day of week")
                };

                // Parse the time string (e.g., "8:00PM", "14:30", etc.)
                if (!DateTime.TryParse(timeString, out DateTime parsedTime))
                {
                    return null;
                }

                // Find the next occurrence of the target day
                DateTime now = DateTime.Now;
                DateTime dateTime = now.Date;
                int daysToAdd = ((int)targetDay - (int)now.DayOfWeek + 7) % 7;
                if (daysToAdd == 0 && dateTime.TimeOfDay > parsedTime.TimeOfDay)
                {
                    daysToAdd = 7;
                }
                dateTime = dateTime.AddDays(daysToAdd).Add(parsedTime.TimeOfDay);

                // Return in SQLite DateTime format (yyyy-MM-dd HH:mm:ss)
                return dateTime.ToString("yyyy-MM-dd HH:mm:ss");
            }
            catch
            {
                return null;
            }
        }
    }
}
