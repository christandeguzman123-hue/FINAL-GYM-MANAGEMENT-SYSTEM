namespace Gym_Management_System
{
    partial class Form6
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Panel pnlSidebar;
        private Label lblGymAdmin;
        private Button btnDashboard;
        private Button btnMembers;
        private Button btnPayments;
        private Button btnClasses;
        private Button btnLogout;
        private Label lblDashboardTitle;
        private Panel pnlTotalMembers;
        private Label lblTotalMembersIcon;
        private Label lblTotalMembersTitle;
        private Label lblTotalMembersValue;
        private Panel pnlActiveClasses;
        private Label lblActiveClassesIcon;
        private Label lblActiveClassesTitle;
        private Label lblActiveClassesValue;
        private Panel pnlMonthlyRevenue;
        private Label lblMonthlyRevenueIcon;
        private Label lblMonthlyRevenueTitle;
        private Label lblMonthlyRevenueValue;
        private Panel pnlGrowth;
        private Label lblGrowthIcon;
        private Label lblGrowthTitle;
        private Label lblGrowthValue;
        private Label lblRecentMembersTitle;
        private Panel pnlRecentMembers;
        private DataGridView dgvRecentMembers;
        private Label lblPaymentHistoryTitle;
        private Panel pnlPaymentHistory;
        private DataGridView dgvPaymentHistory;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form6));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlSidebar = new Panel();
            lblGymAdmin = new Label();
            btnDashboard = new Button();
            btnMembers = new Button();
            btnPayments = new Button();
            btnClasses = new Button();
            btnLogout = new Button();
            lblDashboardTitle = new Label();
            pnlTotalMembers = new Panel();
            lblTotalMembersIcon = new Label();
            lblTotalMembersTitle = new Label();
            lblTotalMembersValue = new Label();
            pnlActiveClasses = new Panel();
            lblActiveClassesIcon = new Label();
            lblActiveClassesTitle = new Label();
            lblActiveClassesValue = new Label();
            pnlMonthlyRevenue = new Panel();
            lblMonthlyRevenueIcon = new Label();
            lblMonthlyRevenueTitle = new Label();
            lblMonthlyRevenueValue = new Label();
            pnlGrowth = new Panel();
            lblGrowthIcon = new Label();
            lblGrowthTitle = new Label();
            lblGrowthValue = new Label();
            lblRecentMembersTitle = new Label();
            pnlRecentMembers = new Panel();
            dgvRecentMembers = new DataGridView();
            lblPaymentHistoryTitle = new Label();
            pnlPaymentHistory = new Panel();
            dgvPaymentHistory = new DataGridView();
            pnlSidebar.SuspendLayout();
            pnlTotalMembers.SuspendLayout();
            pnlActiveClasses.SuspendLayout();
            pnlMonthlyRevenue.SuspendLayout();
            pnlGrowth.SuspendLayout();
            pnlRecentMembers.SuspendLayout();
            pnlPaymentHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentMembers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPaymentHistory).BeginInit();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(72, 52, 143);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnPayments);
            pnlSidebar.Controls.Add(btnClasses);
            pnlSidebar.Controls.Add(btnMembers);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(lblGymAdmin);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(173, 603);
            pnlSidebar.TabIndex = 0;
            // 
            // lblGymAdmin
            // 
            lblGymAdmin.AutoSize = true;
            lblGymAdmin.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblGymAdmin.ForeColor = Color.White;
            lblGymAdmin.Location = new Point(12, 20);
            lblGymAdmin.Name = "lblGymAdmin";
            lblGymAdmin.Size = new Size(127, 30);
            lblGymAdmin.TabIndex = 0;
            lblGymAdmin.Text = "GYM Admin";
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(102, 51, 153);
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10F);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(12, 79);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(149, 45);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "📊 Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // btnMembers
            // 
            btnMembers.BackColor = Color.Transparent;
            btnMembers.Cursor = Cursors.Hand;
            btnMembers.FlatAppearance.BorderSize = 0;
            btnMembers.FlatStyle = FlatStyle.Flat;
            btnMembers.Font = new Font("Segoe UI", 10F);
            btnMembers.ForeColor = Color.White;
            btnMembers.Location = new Point(12, 130);
            btnMembers.Name = "btnMembers";
            btnMembers.Size = new Size(149, 45);
            btnMembers.TabIndex = 2;
            btnMembers.Text = "👥 Members";
            btnMembers.TextAlign = ContentAlignment.MiddleLeft;
            btnMembers.UseVisualStyleBackColor = false;
            btnMembers.Click += BtnMembers_Click;
            // Payments
            // 
            btnPayments.BackColor = Color.Transparent;
            btnPayments.Cursor = Cursors.Hand;
            btnPayments.FlatAppearance.BorderSize = 0;
            btnPayments.FlatStyle = FlatStyle.Flat;
            btnPayments.Font = new Font("Segoe UI", 10F);
            btnPayments.ForeColor = Color.White;
            btnPayments.Location = new Point(12,2321);
            btnPayments.Name = "btnPayments";
            btnPayments.Size = new Size(149, 45);
            btnPayments.TabIndex = 5;
            btnPayments.Text = "💳 Payments";
            btnPayments.TextAlign = ContentAlignment.MiddleLeft;
            btnPayments.UseVisualStyleBackColor = false;
            btnPayments.Click += BtnPayments_Click;
            // 
            // btn
            // btnClasses
            // 
            btnClasses.BackColor = Color.Transparent;
            btnClasses.Cursor = Cursors.Hand;
            btnClasses.FlatAppearance.BorderSize = 0;
            btnClasses.FlatStyle = FlatStyle.Flat;
            btnClasses.Font = new Font("Segoe UI", 10F);
            btnClasses.ForeColor = Color.White;
            btnClasses.Location = new Point(12, 181);
            btnClasses.Name = "btnClasses";
            btnClasses.Size = new Size(149, 45);
            btnClasses.TabIndex = 3;
            btnClasses.Text = "📅 Classes";
            btnClasses.TextAlign = ContentAlignment.MiddleLeft;
            btnClasses.UseVisualStyleBackColor = false;
            btnClasses.Click += BtnClasses_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Transparent;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(12, 555);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(149, 36);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "🚪 Logout";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += BtnLogout_Click;
            // 
            // lblDashboardTitle
            // 
            lblDashboardTitle.AutoSize = true;
            lblDashboardTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblDashboardTitle.ForeColor = Color.FromArgb(50, 50, 50);
            lblDashboardTitle.Location = new Point(194, 20);
            lblDashboardTitle.Name = "lblDashboardTitle";
            lblDashboardTitle.Size = new Size(178, 45);
            lblDashboardTitle.TabIndex = 1;
            lblDashboardTitle.Text = "Dashboard";
            // 
            // pnlTotalMembers
            // 
            pnlTotalMembers.BackColor = Color.White;
            pnlTotalMembers.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalMembers.Controls.Add(lblTotalMembersIcon);
            pnlTotalMembers.Controls.Add(lblTotalMembersTitle);
            pnlTotalMembers.Controls.Add(lblTotalMembersValue);
            pnlTotalMembers.Location = new Point(194, 79);
            pnlTotalMembers.Name = "pnlTotalMembers";
            pnlTotalMembers.Size = new Size(218, 130);
            pnlTotalMembers.TabIndex = 2;
            // 
            // lblTotalMembersIcon
            // 
            lblTotalMembersIcon.AutoSize = true;
            lblTotalMembersIcon.BackColor = Color.FromArgb(102, 153, 255);
            lblTotalMembersIcon.Font = new Font("Segoe UI", 28F);
            lblTotalMembersIcon.ForeColor = Color.White;
            lblTotalMembersIcon.Location = new Point(15, 15);
            lblTotalMembersIcon.Name = "lblTotalMembersIcon";
            lblTotalMembersIcon.Size = new Size(42, 50);
            lblTotalMembersIcon.TabIndex = 0;
            lblTotalMembersIcon.Text = "👤";
            // 
            // lblTotalMembersTitle
            // 
            lblTotalMembersTitle.AutoSize = true;
            lblTotalMembersTitle.Font = new Font("Segoe UI", 9F);
            lblTotalMembersTitle.ForeColor = Color.FromArgb(150, 150, 150);
            lblTotalMembersTitle.Location = new Point(15, 72);
            lblTotalMembersTitle.Name = "lblTotalMembersTitle";
            lblTotalMembersTitle.Size = new Size(83, 15);
            lblTotalMembersTitle.TabIndex = 1;
            lblTotalMembersTitle.Text = "Total Members";
            // 
            // lblTotalMembersValue
            // 
            lblTotalMembersValue.AutoSize = true;
            lblTotalMembersValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTotalMembersValue.ForeColor = Color.FromArgb(50, 50, 50);
            lblTotalMembersValue.Location = new Point(15, 95);
            lblTotalMembersValue.Name = "lblTotalMembersValue";
            lblTotalMembersValue.Size = new Size(75, 37);
            lblTotalMembersValue.TabIndex = 2;
            lblTotalMembersValue.Text = "456";
            // 
            // pnlActiveClasses
            // 
            pnlActiveClasses.BackColor = Color.White;
            pnlActiveClasses.BorderStyle = BorderStyle.FixedSingle;
            pnlActiveClasses.Controls.Add(lblActiveClassesIcon);
            pnlActiveClasses.Controls.Add(lblActiveClassesTitle);
            pnlActiveClasses.Controls.Add(lblActiveClassesValue);
            pnlActiveClasses.Location = new Point(428, 79);
            pnlActiveClasses.Name = "pnlActiveClasses";
            pnlActiveClasses.Size = new Size(218, 130);
            pnlActiveClasses.TabIndex = 3;
            // 
            // lblActiveClassesIcon
            // 
            lblActiveClassesIcon.AutoSize = true;
            lblActiveClassesIcon.BackColor = Color.FromArgb(102, 204, 102);
            lblActiveClassesIcon.Font = new Font("Segoe UI", 28F);
            lblActiveClassesIcon.ForeColor = Color.White;
            lblActiveClassesIcon.Location = new Point(15, 15);
            lblActiveClassesIcon.Name = "lblActiveClassesIcon";
            lblActiveClassesIcon.Size = new Size(42, 50);
            lblActiveClassesIcon.TabIndex = 0;
            lblActiveClassesIcon.Text = "📅";
            // 
            // lblActiveClassesTitle
            // 
            lblActiveClassesTitle.AutoSize = true;
            lblActiveClassesTitle.Font = new Font("Segoe UI", 9F);
            lblActiveClassesTitle.ForeColor = Color.FromArgb(150, 150, 150);
            lblActiveClassesTitle.Location = new Point(15, 72);
            lblActiveClassesTitle.Name = "lblActiveClassesTitle";
            lblActiveClassesTitle.Size = new Size(81, 15);
            lblActiveClassesTitle.TabIndex = 1;
            lblActiveClassesTitle.Text = "Active Classes";
            // 
            // lblActiveClassesValue
            // 
            lblActiveClassesValue.AutoSize = true;
            lblActiveClassesValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblActiveClassesValue.ForeColor = Color.FromArgb(50, 50, 50);
            lblActiveClassesValue.Location = new Point(15, 95);
            lblActiveClassesValue.Name = "lblActiveClassesValue";
            lblActiveClassesValue.Size = new Size(41, 37);
            lblActiveClassesValue.TabIndex = 2;
            lblActiveClassesValue.Text = "24";
            // 
            // pnlMonthlyRevenue
            // 
            pnlMonthlyRevenue.BackColor = Color.White;
            pnlMonthlyRevenue.BorderStyle = BorderStyle.FixedSingle;
            pnlMonthlyRevenue.Controls.Add(lblMonthlyRevenueIcon);
            pnlMonthlyRevenue.Controls.Add(lblMonthlyRevenueTitle);
            pnlMonthlyRevenue.Controls.Add(lblMonthlyRevenueValue);
            pnlMonthlyRevenue.Location = new Point(662, 79);
            pnlMonthlyRevenue.Name = "pnlMonthlyRevenue";
            pnlMonthlyRevenue.Size = new Size(218, 130);
            pnlMonthlyRevenue.TabIndex = 4;
            // 
            // lblMonthlyRevenueIcon
            // 
            lblMonthlyRevenueIcon.AutoSize = true;
            lblMonthlyRevenueIcon.BackColor = Color.FromArgb(204, 102, 204);
            lblMonthlyRevenueIcon.Font = new Font("Segoe UI", 28F);
            lblMonthlyRevenueIcon.ForeColor = Color.White;
            lblMonthlyRevenueIcon.Location = new Point(15, 15);
            lblMonthlyRevenueIcon.Name = "lblMonthlyRevenueIcon";
            lblMonthlyRevenueIcon.Size = new Size(42, 50);
            lblMonthlyRevenueIcon.TabIndex = 0;
            lblMonthlyRevenueIcon.Text = "💵";
            // 
            // lblMonthlyRevenueTitle
            // 
            lblMonthlyRevenueTitle.AutoSize = true;
            lblMonthlyRevenueTitle.Font = new Font("Segoe UI", 9F);
            lblMonthlyRevenueTitle.ForeColor = Color.FromArgb(150, 150, 150);
            lblMonthlyRevenueTitle.Location = new Point(15, 72);
            lblMonthlyRevenueTitle.Name = "lblMonthlyRevenueTitle";
            lblMonthlyRevenueTitle.Size = new Size(98, 15);
            lblMonthlyRevenueTitle.TabIndex = 1;
            lblMonthlyRevenueTitle.Text = "Monthly Revenue";
            // 
            // lblMonthlyRevenueValue
            // 
            lblMonthlyRevenueValue.AutoSize = true;
            lblMonthlyRevenueValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblMonthlyRevenueValue.ForeColor = Color.FromArgb(50, 50, 50);
            lblMonthlyRevenueValue.Location = new Point(15, 95);
            lblMonthlyRevenueValue.Name = "lblMonthlyRevenueValue";
            lblMonthlyRevenueValue.Size = new Size(130, 37);
            lblMonthlyRevenueValue.TabIndex = 2;
            lblMonthlyRevenueValue.Text = "$12,450";
            // 
            // pnlGrowth
            // 
            pnlGrowth.BackColor = Color.White;
            pnlGrowth.BorderStyle = BorderStyle.FixedSingle;
            pnlGrowth.Controls.Add(lblGrowthIcon);
            pnlGrowth.Controls.Add(lblGrowthTitle);
            pnlGrowth.Controls.Add(lblGrowthValue);
            pnlGrowth.Location = new Point(896, 79);
            pnlGrowth.Name = "pnlGrowth";
            pnlGrowth.Size = new Size(218, 130);
            pnlGrowth.TabIndex = 5;
            // 
            // lblGrowthIcon
            // 
            lblGrowthIcon.AutoSize = true;
            lblGrowthIcon.BackColor = Color.FromArgb(255, 153, 51);
            lblGrowthIcon.Font = new Font("Segoe UI", 28F);
            lblGrowthIcon.ForeColor = Color.White;
            lblGrowthIcon.Location = new Point(15, 15);
            lblGrowthIcon.Name = "lblGrowthIcon";
            lblGrowthIcon.Size = new Size(42, 50);
            lblGrowthIcon.TabIndex = 0;
            lblGrowthIcon.Text = "📈";
            // 
            // lblGrowthTitle
            // 
            lblGrowthTitle.AutoSize = true;
            lblGrowthTitle.Font = new Font("Segoe UI", 9F);
            lblGrowthTitle.ForeColor = Color.FromArgb(150, 150, 150);
            lblGrowthTitle.Location = new Point(15, 72);
            lblGrowthTitle.Name = "lblGrowthTitle";
            lblGrowthTitle.Size = new Size(50, 15);
            lblGrowthTitle.TabIndex = 1;
            lblGrowthTitle.Text = "Growth";
            // 
            // lblGrowthValue
            // 
            lblGrowthValue.AutoSize = true;
            lblGrowthValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblGrowthValue.ForeColor = Color.FromArgb(50, 50, 50);
            lblGrowthValue.Location = new Point(15, 95);
            lblGrowthValue.Name = "lblGrowthValue";
            lblGrowthValue.Size = new Size(67, 37);
            lblGrowthValue.TabIndex = 2;
            lblGrowthValue.Text = "+ 12%";
            // 
            // lblRecentMembersTitle
            // 
            lblRecentMembersTitle.AutoSize = true;
            lblRecentMembersTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblRecentMembersTitle.ForeColor = Color.FromArgb(50, 50, 50);
            lblRecentMembersTitle.Location = new Point(194, 227);
            lblRecentMembersTitle.Name = "lblRecentMembersTitle";
            lblRecentMembersTitle.Size = new Size(136, 25);
            lblRecentMembersTitle.TabIndex = 6;
            lblRecentMembersTitle.Text = "Recent Members";
            // 
            // pnlRecentMembers
            // 
            pnlRecentMembers.BackColor = Color.White;
            pnlRecentMembers.BorderStyle = BorderStyle.FixedSingle;
            pnlRecentMembers.Controls.Add(dgvRecentMembers);
            pnlRecentMembers.Location = new Point(210, 265);
            pnlRecentMembers.Name = "pnlRecentMembers";
            pnlRecentMembers.Size = new Size(920, 315);
            pnlRecentMembers.TabIndex = 7;
            // 
            // dgvRecentMembers
            // 
            dgvRecentMembers.AllowUserToAddRows = false;
            dgvRecentMembers.AllowUserToDeleteRows = false;
            dgvRecentMembers.AllowUserToResizeRows = false;
            dgvRecentMembers.BackgroundColor = Color.White;
            dgvRecentMembers.BorderStyle = BorderStyle.None;
            dgvRecentMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvRecentMembers.DefaultCellStyle = dataGridViewCellStyle1;
            dgvRecentMembers.Dock = DockStyle.Fill;
            dgvRecentMembers.Location = new Point(0, 0);
            dgvRecentMembers.Name = "dgvRecentMembers";
            dgvRecentMembers.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(242, 242, 242);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvRecentMembers.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvRecentMembers.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dgvRecentMembers.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvRecentMembers.Size = new Size(918, 313);
            dgvRecentMembers.TabIndex = 0;
            // 
            // lblPaymentHistoryTitle
            // 
            lblPaymentHistoryTitle.AutoSize = true;
            lblPaymentHistoryTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPaymentHistoryTitle.ForeColor = Color.FromArgb(50, 50, 50);
            lblPaymentHistoryTitle.Location = new Point(210, 227);
            lblPaymentHistoryTitle.Name = "lblPaymentHistoryTitle";
            lblPaymentHistoryTitle.Size = new Size(136, 25);
            lblPaymentHistoryTitle.TabIndex = 8;
            lblPaymentHistoryTitle.Text = "Payment History";
            lblPaymentHistoryTitle.Visible = false;
            // 
            // pnlPaymentHistory
            // 
            pnlPaymentHistory.BackColor = Color.White;
            pnlPaymentHistory.BorderStyle = BorderStyle.FixedSingle;
            pnlPaymentHistory.Controls.Add(dgvPaymentHistory);
            pnlPaymentHistory.Location = new Point(210, 265);
            pnlPaymentHistory.Name = "pnlPaymentHistory";
            pnlPaymentHistory.Size = new Size(920, 315);
            pnlPaymentHistory.TabIndex = 9;
            pnlPaymentHistory.Visible = false;
            // 
            // dgvPaymentHistory
            // 
            dgvPaymentHistory.AllowUserToAddRows = false;
            dgvPaymentHistory.AllowUserToDeleteRows = false;
            dgvPaymentHistory.AllowUserToResizeRows = false;
            dgvPaymentHistory.BackgroundColor = Color.White;
            dgvPaymentHistory.BorderStyle = BorderStyle.None;
            dgvPaymentHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPaymentHistory.DefaultCellStyle = dataGridViewCellStyle1;
            dgvPaymentHistory.Dock = DockStyle.Fill;
            dgvPaymentHistory.Location = new Point(0, 0);
            dgvPaymentHistory.Name = "dgvPaymentHistory";
            dgvPaymentHistory.ReadOnly = true;
            dgvPaymentHistory.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvPaymentHistory.RowHeadersVisible = false;
            dgvPaymentHistory.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvPaymentHistory.Size = new Size(918, 313);
            dgvPaymentHistory.TabIndex = 0;
            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1126, 603);
            Controls.Add(pnlPaymentHistory);
            Controls.Add(lblPaymentHistoryTitle);
            Controls.Add(pnlRecentMembers);
            Controls.Add(lblRecentMembersTitle);
            Controls.Add(pnlGrowth);
            Controls.Add(pnlMonthlyRevenue);
            Controls.Add(pnlActiveClasses);
            Controls.Add(pnlTotalMembers);
            Controls.Add(lblDashboardTitle);
            Controls.Add(pnlSidebar);
            Name = "Form6";
            Text = "GYM Admin Dashboard";
            Load += Form6_Load;
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlTotalMembers.ResumeLayout(false);
            pnlTotalMembers.PerformLayout();
            pnlActiveClasses.ResumeLayout(false);
            pnlActiveClasses.PerformLayout();
            pnlMonthlyRevenue.ResumeLayout(false);
            pnlMonthlyRevenue.PerformLayout();
            pnlGrowth.ResumeLayout(false);
            pnlGrowth.PerformLayout();
            pnlRecentMembers.ResumeLayout(false);
            pnlPaymentHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecentMembers).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPaymentHistory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}