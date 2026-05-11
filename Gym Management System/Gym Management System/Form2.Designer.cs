namespace Gym_Management_System
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Panel pnlSidebar;
        private Label lblMemberTitle;
        private Label lblMemberName;
        private Button btnDashboard;
        private Button btnBookClass;
        private Button btnMyMembership;
        private Button btnPaymentMethod;
        private Button btnLogout;
        private Panel pnlMainContent;
        private Label lblWelcome;
        private Label lblSubtitle;
        private Panel pnlClassesThisWeek;
        private Panel pnlTotalHours;
        private Panel pnlCurrentStreak;
        private Label lblClassesThisWeek;
        private Label lblTotalHours;
        private Label lblCurrentStreak;
        private Label lblClassesValue;
        private Label lblHoursValue;
        private Label lblStreakValue;
        private Label lblUpcomingClasses;
        private Panel pnlUpcomingClasses;
        private Label lblMembershipStatus;
        private Panel pnlMembershipStatus;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            lblMemberTitle = new Label();
            lblMemberName = new Label();
            btnDashboard = new Button();
            btnBookClass = new Button();
            btnMyMembership = new Button();
            btnPaymentMethod = new Button();
            btnLogout = new Button();
            pnlMainContent = new Panel();
            lblWelcome = new Label();
            lblSubtitle = new Label();
            pnlClassesThisWeek = new Panel();
            pnlTotalHours = new Panel();
            pnlCurrentStreak = new Panel();
            lblClassesThisWeek = new Label();
            lblTotalHours = new Label();
            lblCurrentStreak = new Label();
            lblClassesValue = new Label();
            lblHoursValue = new Label();
            lblStreakValue = new Label();
            lblUpcomingClasses = new Label();
            pnlUpcomingClasses = new Panel();
            lblMembershipStatus = new Label();
            pnlMembershipStatus = new Panel();

            pnlSidebar.SuspendLayout();
            pnlMainContent.SuspendLayout();
            SuspendLayout();

            // pnlSidebar
            pnlSidebar.BackColor = Color.FromArgb(102, 51, 153);
            pnlSidebar.Controls.Add(lblMemberTitle);
            pnlSidebar.Controls.Add(lblMemberName);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(btnBookClass);
            pnlSidebar.Controls.Add(btnMyMembership);
            pnlSidebar.Controls.Add(btnPaymentMethod);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(127, 600);
            pnlSidebar.TabIndex = 0;

            // lblMemberTitle
            lblMemberTitle.AutoSize = true;
            lblMemberTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMemberTitle.ForeColor = Color.White;
            lblMemberTitle.Location = new Point(15, 20);
            lblMemberTitle.Name = "lblMemberTitle";
            lblMemberTitle.Size = new Size(97, 20);
            lblMemberTitle.TabIndex = 0;
            lblMemberTitle.Text = "GYM Member";

            // lblMemberName
            lblMemberName.AutoSize = true;
            lblMemberName.Font = new Font("Segoe UI", 9F);
            lblMemberName.ForeColor = Color.FromArgb(200, 200, 200);
            lblMemberName.Location = new Point(15, 40);
            lblMemberName.Name = "lblMemberName";
            lblMemberName.Size = new Size(60, 15);
            lblMemberName.TabIndex = 1;
            lblMemberName.Text = "John Smith";

            // btnDashboard
            btnDashboard.BackColor = Color.Transparent;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 9F);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(10, 71);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(107, 30);
            btnDashboard.TabIndex = 2;
            btnDashboard.Text = "📊 Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += BtnDashboard_Click;

            // btnBookClass
            btnBookClass.BackColor = Color.Transparent;
            btnBookClass.FlatAppearance.BorderSize = 0;
            btnBookClass.FlatStyle = FlatStyle.Flat;
            btnBookClass.Font = new Font("Segoe UI", 9F);
            btnBookClass.ForeColor = Color.FromArgb(200, 200, 200);
            btnBookClass.Location = new Point(10, 110);
            btnBookClass.Name = "btnBookClass";
            btnBookClass.Size = new Size(107, 30);
            btnBookClass.TabIndex = 3;
            btnBookClass.Text = "📅 Book Class";
            btnBookClass.TextAlign = ContentAlignment.MiddleLeft;
            btnBookClass.UseVisualStyleBackColor = false;
            btnBookClass.Click += BtnBookClass_Click;

            // btnMyMembership
            btnMyMembership.BackColor = Color.Transparent;
            btnMyMembership.FlatAppearance.BorderSize = 0;
            btnMyMembership.FlatStyle = FlatStyle.Flat;
            btnMyMembership.Font = new Font("Segoe UI", 9F);
            btnMyMembership.ForeColor = Color.FromArgb(200, 200, 200);
            btnMyMembership.Location = new Point(10, 149);
            btnMyMembership.Name = "btnMyMembership";
            btnMyMembership.Size = new Size(107, 30);
            btnMyMembership.TabIndex = 4;
            btnMyMembership.Text = "💳 My Membership";
            btnMyMembership.TextAlign = ContentAlignment.MiddleLeft;
            btnMyMembership.UseVisualStyleBackColor = false;
            btnMyMembership.Click += BtnMyMembership_Click;

            // btnPaymentMethod
            btnPaymentMethod.BackColor = Color.Transparent;
            btnPaymentMethod.FlatAppearance.BorderSize = 0;
            btnPaymentMethod.FlatStyle = FlatStyle.Flat;
            btnPaymentMethod.Font = new Font("Segoe UI", 9F);
            btnPaymentMethod.ForeColor = Color.FromArgb(200, 200, 200);
            btnPaymentMethod.Location = new Point(10, 188);
            btnPaymentMethod.Name = "btnPaymentMethod";
            btnPaymentMethod.Size = new Size(107, 30);
            btnPaymentMethod.TabIndex = 5;
            btnPaymentMethod.Text = "💰 Payment";
            btnPaymentMethod.TextAlign = ContentAlignment.MiddleLeft;
            btnPaymentMethod.UseVisualStyleBackColor = false;
            btnPaymentMethod.Click += BtnPaymentMethod_Click;

            // btnLogout
            btnLogout.BackColor = Color.Transparent;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9F);
            btnLogout.ForeColor = Color.FromArgb(200, 200, 200);
            btnLogout.Location = new Point(10, 550);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(107, 30);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "🚪 Logout";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += BtnLogout_Click;

            // pnlMainContent
            pnlMainContent.BackColor = Color.White;
            pnlMainContent.Controls.Add(lblWelcome);
            pnlMainContent.Controls.Add(lblSubtitle);
            pnlMainContent.Controls.Add(pnlClassesThisWeek);
            pnlMainContent.Controls.Add(pnlTotalHours);
            pnlMainContent.Controls.Add(pnlCurrentStreak);
            pnlMainContent.Controls.Add(lblUpcomingClasses);
            pnlMainContent.Controls.Add(pnlUpcomingClasses);
            pnlMainContent.Controls.Add(lblMembershipStatus);
            pnlMainContent.Controls.Add(pnlMembershipStatus);
            pnlMainContent.Dock = DockStyle.Fill;
            pnlMainContent.Location = new Point(127, 0);
            pnlMainContent.Name = "pnlMainContent";
            pnlMainContent.Size = new Size(927, 600);
            pnlMainContent.TabIndex = 1;

            // lblWelcome
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(40, 40, 40);
            lblWelcome.Location = new Point(20, 20);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(267, 37);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome back, John!";

            // lblSubtitle
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(150, 150, 150);
            lblSubtitle.Location = new Point(20, 55);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(198, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Here's your fitness summary";

            // pnlClassesThisWeek
            pnlClassesThisWeek.BackColor = Color.FromArgb(240, 245, 255);
            pnlClassesThisWeek.BorderStyle = BorderStyle.FixedSingle;
            pnlClassesThisWeek.Controls.Add(lblClassesThisWeek);
            pnlClassesThisWeek.Controls.Add(lblClassesValue);
            pnlClassesThisWeek.Location = new Point(155, 85);
            pnlClassesThisWeek.Name = "pnlClassesThisWeek";
            pnlClassesThisWeek.Size = new Size(180, 100);
            pnlClassesThisWeek.TabIndex = 2;

            // lblClassesThisWeek
            lblClassesThisWeek.AutoSize = true;
            lblClassesThisWeek.Font = new Font("Segoe UI", 9F);
            lblClassesThisWeek.ForeColor = Color.FromArgb(100, 150, 200);
            lblClassesThisWeek.Location = new Point(50, 15);
            lblClassesThisWeek.Name = "lblClassesThisWeek";
            lblClassesThisWeek.Size = new Size(106, 15);
            lblClassesThisWeek.TabIndex = 0;
            lblClassesThisWeek.Text = "Classes This Week";

            // lblClassesValue
            lblClassesValue.AutoSize = true;
            lblClassesValue.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            lblClassesValue.ForeColor = Color.FromArgb(100, 150, 200);
            lblClassesValue.Location = new Point(65, 45);
            lblClassesValue.Name = "lblClassesValue";
            lblClassesValue.Size = new Size(50, 57);
            lblClassesValue.TabIndex = 1;
            lblClassesValue.Text = "5";

            // pnlTotalHours
            pnlTotalHours.BackColor = Color.FromArgb(240, 255, 240);
            pnlTotalHours.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalHours.Controls.Add(lblTotalHours);
            pnlTotalHours.Controls.Add(lblHoursValue);
            pnlTotalHours.Location = new Point(380, 85);
            pnlTotalHours.Name = "pnlTotalHours";
            pnlTotalHours.Size = new Size(180, 100);
            pnlTotalHours.TabIndex = 3;

            // lblTotalHours
            lblTotalHours.AutoSize = true;
            lblTotalHours.Font = new Font("Segoe UI", 9F);
            lblTotalHours.ForeColor = Color.FromArgb(60, 180, 100);
            lblTotalHours.Location = new Point(55, 15);
            lblTotalHours.Name = "lblTotalHours";
            lblTotalHours.Size = new Size(70, 15);
            lblTotalHours.TabIndex = 0;
            lblTotalHours.Text = "Total Hours";

            // lblHoursValue
            lblHoursValue.AutoSize = true;
            lblHoursValue.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            lblHoursValue.ForeColor = Color.FromArgb(60, 180, 100);
            lblHoursValue.Location = new Point(60, 45);
            lblHoursValue.Name = "lblHoursValue";
            lblHoursValue.Size = new Size(60, 57);
            lblHoursValue.TabIndex = 1;
            lblHoursValue.Text = "4.5";

            // pnlCurrentStreak
            pnlCurrentStreak.BackColor = Color.FromArgb(255, 245, 240);
            pnlCurrentStreak.BorderStyle = BorderStyle.FixedSingle;
            pnlCurrentStreak.Controls.Add(lblCurrentStreak);
            pnlCurrentStreak.Controls.Add(lblStreakValue);
            pnlCurrentStreak.Location = new Point(605, 85);
            pnlCurrentStreak.Name = "pnlCurrentStreak";
            pnlCurrentStreak.Size = new Size(180, 100);
            pnlCurrentStreak.TabIndex = 4;

            // lblCurrentStreak
            lblCurrentStreak.AutoSize = true;
            lblCurrentStreak.Font = new Font("Segoe UI", 9F);
            lblCurrentStreak.ForeColor = Color.FromArgb(255, 140, 50);
            lblCurrentStreak.Location = new Point(50, 15);
            lblCurrentStreak.Name = "lblCurrentStreak";
            lblCurrentStreak.Size = new Size(80, 15);
            lblCurrentStreak.TabIndex = 0;
            lblCurrentStreak.Text = "Current Streak";

            // lblStreakValue
            lblStreakValue.AutoSize = true;
            lblStreakValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblStreakValue.ForeColor = Color.FromArgb(255, 140, 50);
            lblStreakValue.Location = new Point(50, 50);
            lblStreakValue.Name = "lblStreakValue";
            lblStreakValue.Size = new Size(80, 37);
            lblStreakValue.TabIndex = 1;
            lblStreakValue.Text = "8 days";

            // lblUpcomingClasses
            lblUpcomingClasses.AutoSize = true;
            lblUpcomingClasses.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblUpcomingClasses.ForeColor = Color.FromArgb(40, 40, 40);
            lblUpcomingClasses.Location = new Point(20, 200);
            lblUpcomingClasses.Name = "lblUpcomingClasses";
            lblUpcomingClasses.Size = new Size(138, 21);
            lblUpcomingClasses.TabIndex = 5;
            lblUpcomingClasses.Text = "Upcoming Classes";

            // pnlUpcomingClasses
            pnlUpcomingClasses.BackColor = Color.FromArgb(250, 250, 250);
            pnlUpcomingClasses.BorderStyle = BorderStyle.FixedSingle;
            pnlUpcomingClasses.Location = new Point(20, 230);
            pnlUpcomingClasses.Name = "pnlUpcomingClasses";
            pnlUpcomingClasses.Size = new Size(430, 330);
            pnlUpcomingClasses.TabIndex = 6;

            // lblMembershipStatus
            lblMembershipStatus.AutoSize = true;
            lblMembershipStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMembershipStatus.ForeColor = Color.FromArgb(40, 40, 40);
            lblMembershipStatus.Location = new Point(480, 200);
            lblMembershipStatus.Name = "lblMembershipStatus";
            lblMembershipStatus.Size = new Size(140, 21);
            lblMembershipStatus.TabIndex = 7;
            lblMembershipStatus.Text = "Membership Status";

            // pnlMembershipStatus
            pnlMembershipStatus.BackColor = Color.FromArgb(102, 51, 153);
            pnlMembershipStatus.BorderStyle = BorderStyle.FixedSingle;
            pnlMembershipStatus.Location = new Point(480, 230);
            pnlMembershipStatus.Name = "pnlMembershipStatus";
            pnlMembershipStatus.Size = new Size(427, 330);
            pnlMembershipStatus.TabIndex = 8;

            // Form2
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1054, 600);
            Controls.Add(pnlMainContent);
            Controls.Add(pnlSidebar);
            Name = "Form2";
            Text = "Gym Management System - Member Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlMainContent.ResumeLayout(false);
            pnlMainContent.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}