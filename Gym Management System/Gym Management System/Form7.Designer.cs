namespace Gym_Management_System
{
    partial class Form7
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Label lblMembersTitle;
        private TextBox txtSearchMembers;
        private Label lblSearchIcon;
        private Button btnAddMember;
        private Button btnManagePayments;
        private Button btnBack;
        private DataGridView dgvMembers;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colPlan;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewButtonColumn colActions;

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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lblMembersTitle = new Label();
            txtSearchMembers = new TextBox();
            lblSearchIcon = new Label();
            btnAddMember = new Button();
            btnManagePayments = new Button();
            btnBack = new Button();
            dgvMembers = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colPlan = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colActions = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)dgvMembers).BeginInit();
            SuspendLayout();
            // 
            // lblMembersTitle
            // 
            lblMembersTitle.AutoSize = true;
            lblMembersTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblMembersTitle.ForeColor = Color.FromArgb(50, 50, 50);
            lblMembersTitle.Location = new Point(20, 20);
            lblMembersTitle.Name = "lblMembersTitle";
            lblMembersTitle.Size = new Size(146, 45);
            lblMembersTitle.TabIndex = 0;
            lblMembersTitle.Text = "Members";
            // 
            // btnAddMember
            // 
            btnAddMember.BackColor = Color.FromArgb(102, 51, 153);
            btnAddMember.Cursor = Cursors.Hand;
            btnAddMember.FlatAppearance.BorderSize = 0;
            btnAddMember.FlatStyle = FlatStyle.Flat;
            btnAddMember.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddMember.ForeColor = Color.White;
            btnAddMember.Location = new Point(697, 20);
            btnAddMember.Name = "btnAddMember";
            btnAddMember.Size = new Size(130, 40);
            btnAddMember.TabIndex = 1;
            btnAddMember.Text = "+ Add Member";
            btnAddMember.UseVisualStyleBackColor = false;
            btnAddMember.Click += BtnAddMember_Click;
            // 
            // btnManagePayments
            // 
            btnManagePayments.BackColor = Color.FromArgb(0, 150, 136);
            btnManagePayments.Cursor = Cursors.Hand;
            btnManagePayments.FlatAppearance.BorderSize = 0;
            btnManagePayments.FlatStyle = FlatStyle.Flat;
            btnManagePayments.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnManagePayments.ForeColor = Color.White;
            btnManagePayments.Location = new Point(831, 20);
            btnManagePayments.Name = "btnManagePayments";
            btnManagePayments.Size = new Size(140, 40);
            btnManagePayments.TabIndex = 7;
            btnManagePayments.Text = "💳 Payments";
            btnManagePayments.UseVisualStyleBackColor = false;
            btnManagePayments.Click += BtnManagePayments_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(242, 242, 242);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 1;
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10F);
            btnBack.ForeColor = Color.FromArgb(100, 100, 100);
            btnBack.Location = new Point(20, 20);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(40, 40);
            btnBack.TabIndex = 6;
            btnBack.Text = "←";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += BtnBack_Click;
            // 
            // txtSearchMembers
            // 
            txtSearchMembers.BackColor = Color.FromArgb(245, 245, 245);
            txtSearchMembers.BorderStyle = BorderStyle.FixedSingle;
            txtSearchMembers.Font = new Font("Segoe UI", 10F);
            txtSearchMembers.ForeColor = Color.FromArgb(150, 150, 150);
            txtSearchMembers.Location = new Point(20, 80);
            txtSearchMembers.Name = "txtSearchMembers";
            txtSearchMembers.PlaceholderText = "Search members...";
            txtSearchMembers.Size = new Size(941, 27);
            txtSearchMembers.TabIndex = 2;
            txtSearchMembers.TextChanged += TxtSearchMembers_TextChanged;
            // 
            // lblSearchIcon
            // 
            lblSearchIcon.AutoSize = true;
            lblSearchIcon.Font = new Font("Segoe UI", 12F);
            lblSearchIcon.ForeColor = Color.FromArgb(150, 150, 150);
            lblSearchIcon.Location = new Point(28, 82);
            lblSearchIcon.Name = "lblSearchIcon";
            lblSearchIcon.Size = new Size(18, 21);
            lblSearchIcon.TabIndex = 3;
            lblSearchIcon.Text = "🔍";
            // 
            // dgvMembers
            // 
            dgvMembers.AllowUserToAddRows = false;
            dgvMembers.AllowUserToDeleteRows = false;
            dgvMembers.AllowUserToResizeRows = false;
            dgvMembers.BackgroundColor = Color.White;
            dgvMembers.BorderStyle = BorderStyle.None;
            dgvMembers.ColumnHeadersHeight = 35;
            dgvMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(242, 242, 242);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(100, 100, 100);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(242, 242, 242);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(100, 100, 100);
            dgvMembers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvMembers.Columns.AddRange(new DataGridViewColumn[] { colName, colEmail, colPhone, colPlan, colStatus, colActions });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(242, 242, 242);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvMembers.DefaultCellStyle = dataGridViewCellStyle2;
            dgvMembers.Dock = DockStyle.Bottom;
            dgvMembers.Location = new Point(0, 120);
            dgvMembers.Name = "dgvMembers";
            dgvMembers.ReadOnly = true;
            dgvMembers.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dgvMembers.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvMembers.Size = new Size(982, 410);
            dgvMembers.TabIndex = 4;
            dgvMembers.CellClick += DgvMembers_CellClick;
            // 
            // colName
            // 
            colName.DataPropertyName = "Name";
            colName.HeaderText = "Name";
            colName.Name = "colName";
            colName.Width = 150;
            // 
            // colEmail
            // 
            colEmail.DataPropertyName = "Email";
            colEmail.HeaderText = "Email";
            colEmail.Name = "colEmail";
            colEmail.Width = 200;
            // 
            // colPhone
            // 
            colPhone.DataPropertyName = "Phone";
            colPhone.HeaderText = "Phone";
            colPhone.Name = "colPhone";
            colPhone.Width = 120;
            // 
            // colPlan
            // 
            colPlan.DataPropertyName = "Plan";
            colPlan.HeaderText = "Plan";
            colPlan.Name = "colPlan";
            colPlan.Width = 100;
            // 
            // colStatus
            // 
            colStatus.DataPropertyName = "Status";
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.Width = 100;
            // 
            // colActions
            // 
            colActions.HeaderText = "Actions";
            colActions.Name = "colActions";
            colActions.Text = "🗑";
            colActions.UseColumnTextForButtonValue = true;
            colActions.Width = 80;
            // 
            // Form7
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 530);
            Controls.Add(dgvMembers);
            Controls.Add(lblSearchIcon);
            Controls.Add(txtSearchMembers);
            Controls.Add(btnBack);
            Controls.Add(btnManagePayments);
            Controls.Add(btnAddMember);
            Controls.Add(lblMembersTitle);
            Name = "Form7";
            Text = "Members Management";
            Load += Form7_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMembers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}