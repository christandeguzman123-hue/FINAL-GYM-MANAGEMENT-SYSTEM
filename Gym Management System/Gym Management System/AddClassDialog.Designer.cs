namespace Gym_Management_System
{
    partial class AddClassDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblClassName;
        private TextBox txtClassName;
        private Label lblInstructor;
        private TextBox txtInstructor;
        private Label lblSchedule;
        private TextBox txtSchedule;
        private Label lblTime;
        private TextBox txtTime;
        private Label lblDuration;
        private TextBox txtDuration;
        private Label lblCapacity;
        private TextBox txtCapacity;
        private Button btnSave;
        private Button btnCancel;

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
            lblTitle = new Label();
            lblClassName = new Label();
            txtClassName = new TextBox();
            lblInstructor = new Label();
            txtInstructor = new TextBox();
            lblSchedule = new Label();
            txtSchedule = new TextBox();
            lblTime = new Label();
            txtTime = new TextBox();
            lblDuration = new Label();
            txtDuration = new TextBox();
            lblCapacity = new Label();
            txtCapacity = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(50, 50, 50);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(105, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add Class";
            // 
            // lblClassName
            // 
            lblClassName.AutoSize = true;
            lblClassName.Font = new Font("Segoe UI", 10F);
            lblClassName.Location = new Point(20, 60);
            lblClassName.Name = "lblClassName";
            lblClassName.Size = new Size(78, 19);
            lblClassName.TabIndex = 1;
            lblClassName.Text = "Class Name";
            // 
            // txtClassName
            // 
            txtClassName.BorderStyle = BorderStyle.FixedSingle;
            txtClassName.Font = new Font("Segoe UI", 10F);
            txtClassName.Location = new Point(20, 82);
            txtClassName.Name = "txtClassName";
            txtClassName.Size = new Size(340, 27);
            txtClassName.TabIndex = 2;
            // 
            // lblInstructor
            // 
            lblInstructor.AutoSize = true;
            lblInstructor.Font = new Font("Segoe UI", 10F);
            lblInstructor.Location = new Point(20, 115);
            lblInstructor.Name = "lblInstructor";
            lblInstructor.Size = new Size(67, 19);
            lblInstructor.TabIndex = 3;
            lblInstructor.Text = "Instructor";
            // 
            // txtInstructor
            // 
            txtInstructor.BorderStyle = BorderStyle.FixedSingle;
            txtInstructor.Font = new Font("Segoe UI", 10F);
            txtInstructor.Location = new Point(20, 137);
            txtInstructor.Name = "txtInstructor";
            txtInstructor.Size = new Size(340, 27);
            txtInstructor.TabIndex = 4;
            // 
            // lblSchedule
            // 
            lblSchedule.AutoSize = true;
            lblSchedule.Font = new Font("Segoe UI", 10F);
            lblSchedule.Location = new Point(20, 170);
            lblSchedule.Name = "lblSchedule";
            lblSchedule.Size = new Size(121, 19);
            lblSchedule.TabIndex = 5;
            lblSchedule.Text = "Schedule (e.g., Mon)";
            // 
            // txtSchedule
            // 
            txtSchedule.BorderStyle = BorderStyle.FixedSingle;
            txtSchedule.Font = new Font("Segoe UI", 10F);
            txtSchedule.Location = new Point(20, 192);
            txtSchedule.Name = "txtSchedule";
            txtSchedule.Size = new Size(340, 27);
            txtSchedule.TabIndex = 6;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI", 10F);
            lblTime.Location = new Point(20, 225);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(116, 19);
            lblTime.TabIndex = 7;
            lblTime.Text = "Time (e.g., 7:00 AM)";
            // 
            // txtTime
            // 
            txtTime.BorderStyle = BorderStyle.FixedSingle;
            txtTime.Font = new Font("Segoe UI", 10F);
            txtTime.Location = new Point(20, 247);
            txtTime.Name = "txtTime";
            txtTime.Size = new Size(340, 27);
            txtTime.TabIndex = 8;
            // 
            // lblDuration
            // 
            lblDuration.AutoSize = true;
            lblDuration.Font = new Font("Segoe UI", 10F);
            lblDuration.Location = new Point(20, 280);
            lblDuration.Name = "lblDuration";
            lblDuration.Size = new Size(97, 19);
            lblDuration.TabIndex = 9;
            lblDuration.Text = "Duration (mins)";
            // 
            // txtDuration
            // 
            txtDuration.BorderStyle = BorderStyle.FixedSingle;
            txtDuration.Font = new Font("Segoe UI", 10F);
            txtDuration.Location = new Point(20, 302);
            txtDuration.Name = "txtDuration";
            txtDuration.Size = new Size(340, 27);
            txtDuration.TabIndex = 10;
            // 
            // lblCapacity
            // 
            lblCapacity.AutoSize = true;
            lblCapacity.Font = new Font("Segoe UI", 10F);
            lblCapacity.Location = new Point(20, 335);
            lblCapacity.Name = "lblCapacity";
            lblCapacity.Size = new Size(118, 19);
            lblCapacity.TabIndex = 11;
            lblCapacity.Text = "Max Capacity";
            // 
            // txtCapacity
            // 
            txtCapacity.BorderStyle = BorderStyle.FixedSingle;
            txtCapacity.Font = new Font("Segoe UI", 10F);
            txtCapacity.Location = new Point(20, 357);
            txtCapacity.Name = "txtCapacity";
            txtCapacity.Size = new Size(340, 27);
            txtCapacity.TabIndex = 12;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(102, 51, 153);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(188, 410);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(80, 35);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(242, 242, 242);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = Color.FromArgb(100, 100, 100);
            btnCancel.Location = new Point(280, 410);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 35);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // AddClassDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(380, 460);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtCapacity);
            Controls.Add(lblCapacity);
            Controls.Add(txtDuration);
            Controls.Add(lblDuration);
            Controls.Add(txtTime);
            Controls.Add(lblTime);
            Controls.Add(txtSchedule);
            Controls.Add(lblSchedule);
            Controls.Add(txtInstructor);
            Controls.Add(lblInstructor);
            Controls.Add(txtClassName);
            Controls.Add(lblClassName);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddClassDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add New Class";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
