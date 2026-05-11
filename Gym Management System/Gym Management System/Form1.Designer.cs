namespace Gym_Management_System
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Label lblGymTitle;
        private Label lblSubtitle;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblLoginAs;
        private Button btnMember;
        private Button btnAdmin;
        private Button btnSignIn;
        private Button btnRegister;
        private PictureBox pictureBoxLogo;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblGymTitle = new Label();
            lblSubtitle = new Label();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblLoginAs = new Label();
            btnMember = new Button();
            btnAdmin = new Button();
            btnSignIn = new Button();
            pictureBoxLogo = new PictureBox();
            btnRegister = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            SuspendLayout();
            // 
            // lblGymTitle
            // 
            lblGymTitle.AutoSize = true;
            lblGymTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblGymTitle.ForeColor = Color.FromArgb(40, 40, 40);
            lblGymTitle.Location = new Point(55, 100);
            lblGymTitle.Name = "lblGymTitle";
            lblGymTitle.Size = new Size(311, 32);
            lblGymTitle.TabIndex = 1;
            lblGymTitle.Text = "Gym Management System";
            lblGymTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(150, 150, 150);
            lblSubtitle.Location = new Point(135, 135);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(124, 19);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Sign in to continue";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F);
            lblEmail.ForeColor = Color.FromArgb(40, 40, 40);
            lblEmail.Location = new Point(28, 165);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(36, 15);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(28, 183);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email.....";
            txtEmail.Size = new Size(337, 25);
            txtEmail.TabIndex = 4;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F);
            lblPassword.ForeColor = Color.FromArgb(40, 40, 40);
            lblPassword.Location = new Point(28, 220);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(57, 15);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(28, 238);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "••••••••";
            txtPassword.Size = new Size(337, 25);
            txtPassword.TabIndex = 6;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblLoginAs
            // 
            lblLoginAs.AutoSize = true;
            lblLoginAs.Font = new Font("Segoe UI", 9F);
            lblLoginAs.ForeColor = Color.FromArgb(40, 40, 40);
            lblLoginAs.Location = new Point(28, 275);
            lblLoginAs.Name = "lblLoginAs";
            lblLoginAs.Size = new Size(51, 15);
            lblLoginAs.TabIndex = 7;
            lblLoginAs.Text = "Login as";
            // 
            // btnMember
            // 
            btnMember.BackColor = Color.White;
            btnMember.FlatAppearance.BorderColor = Color.FromArgb(102, 51, 153);
            btnMember.FlatAppearance.BorderSize = 2;
            btnMember.FlatStyle = FlatStyle.Flat;
            btnMember.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnMember.ForeColor = Color.FromArgb(102, 51, 153);
            btnMember.Location = new Point(85, 298);
            btnMember.Name = "btnMember";
            btnMember.Size = new Size(100, 35);
            btnMember.TabIndex = 8;
            btnMember.Text = "Member";
            btnMember.UseVisualStyleBackColor = false;
            // 
            // btnAdmin
            // 
            btnAdmin.BackColor = Color.White;
            btnAdmin.FlatAppearance.BorderColor = Color.FromArgb(102, 51, 153);
            btnAdmin.FlatAppearance.BorderSize = 2;
            btnAdmin.FlatStyle = FlatStyle.Flat;
            btnAdmin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdmin.ForeColor = Color.FromArgb(102, 51, 153);
            btnAdmin.Location = new Point(208, 298);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(100, 35);
            btnAdmin.TabIndex = 9;
            btnAdmin.Text = "Admin";
            btnAdmin.UseVisualStyleBackColor = false;
            // 
            // btnSignIn
            // 
            btnSignIn.BackColor = Color.FromArgb(102, 51, 153);
            btnSignIn.FlatStyle = FlatStyle.Flat;
            btnSignIn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSignIn.ForeColor = Color.White;
            btnSignIn.Location = new Point(28, 355);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new Size(337, 45);
            btnSignIn.TabIndex = 10;
            btnSignIn.Text = "Sign In";
            btnSignIn.UseVisualStyleBackColor = false;
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.BackColor = Color.White;
            pictureBoxLogo.Image = (Image)resources.GetObject("pictureBoxLogo.Image");
            pictureBoxLogo.Location = new Point(161, 20);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(70, 70);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxLogo.TabIndex = 0;
            pictureBoxLogo.TabStop = false;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(102, 51, 153);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(28, 415);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(337, 40);
            btnRegister.TabIndex = 11;
            btnRegister.Text = "Don't have an account? Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += BtnRegister_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(393, 501);
            Controls.Add(btnRegister);
            Controls.Add(pictureBoxLogo);
            Controls.Add(lblGymTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblLoginAs);
            Controls.Add(btnMember);
            Controls.Add(btnAdmin);
            Controls.Add(btnSignIn);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gym Management System - Login";
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
