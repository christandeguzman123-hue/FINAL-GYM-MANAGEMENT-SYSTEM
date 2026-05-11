namespace Gym_Management_System
{
    using Gym_Management_System.Database;

    public partial class Form1 : Form
    {
        private bool isMemberSelected = false;
        private bool isAdminSelected = false;

        public Form1()
        {
            InitializeComponent();
            // Initialize database on form load
            new DatabaseManager();
            CreateLogo();
            StyleButtons();
            ResetButtonStates();
        }

        private void CreateLogo()
        {
            Bitmap logoBitmap = new Bitmap(70, 70);
            using (Graphics g = Graphics.FromImage(logoBitmap))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (Brush brush = new SolidBrush(Color.FromArgb(102, 51, 153))) // Purple
                {
                    g.FillEllipse(brush, 0, 0, 70, 70);
                }
                using (Font font = new Font("Arial", 20, FontStyle.Bold))
                using (Brush textBrush = new SolidBrush(Color.White))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    g.DrawString("GMS", font, textBrush, new RectangleF(0, 0, 70, 70), sf);
                }
            }
            pictureBoxLogo.Image = logoBitmap;
        }

        private void StyleButtons()
        {
            // Style Member button
            btnMember.MouseEnter += (s, e) =>
            {
                if (!isMemberSelected)
                {
                    btnMember.BackColor = Color.FromArgb(245, 245, 245);
                }
            };
            btnMember.MouseLeave += (s, e) =>
            {
                if (!isMemberSelected)
                {
                    btnMember.BackColor = Color.White;
                }
            };
            btnMember.Click += BtnMember_Click;

            // Style Admin button
            btnAdmin.MouseEnter += (s, e) =>
            {
                if (!isAdminSelected)
                {
                    btnAdmin.BackColor = Color.FromArgb(245, 245, 245);
                }
            };
            btnAdmin.MouseLeave += (s, e) =>
            {
                if (!isAdminSelected)
                {
                    btnAdmin.BackColor = Color.White;
                }
            };
            btnAdmin.Click += BtnAdmin_Click;

            // Style Sign In button
            btnSignIn.MouseEnter += (s, e) =>
            {
                btnSignIn.BackColor = Color.FromArgb(80, 35, 120);
            };
            btnSignIn.MouseLeave += (s, e) =>
            {
                btnSignIn.BackColor = Color.FromArgb(102, 51, 153);
            };
            btnSignIn.Click += BtnSignIn_Click;

            // Style Register button
            btnRegister.MouseEnter += (s, e) =>
            {
                btnRegister.BackColor = Color.FromArgb(80, 35, 120);
            };
            btnRegister.MouseLeave += (s, e) =>
            {
                btnRegister.BackColor = Color.FromArgb(102, 51, 153);
            };
            btnRegister.Click += BtnRegister_Click;
        }

        private void ResetButtonStates()
        {
            isMemberSelected = false;
            isAdminSelected = false;
            btnMember.BackColor = Color.White;
            btnMember.ForeColor = Color.FromArgb(102, 51, 153);
            btnAdmin.BackColor = Color.White;
            btnAdmin.ForeColor = Color.FromArgb(102, 51, 153);
        }

        private void BtnMember_Click(object sender, EventArgs e)
        {
            isMemberSelected = true;
            isAdminSelected = false;

            btnMember.BackColor = Color.FromArgb(102, 51, 153);
            btnMember.ForeColor = Color.White;
            btnMember.FlatAppearance.BorderColor = Color.FromArgb(102, 51, 153);

            btnAdmin.BackColor = Color.White;
            btnAdmin.ForeColor = Color.FromArgb(102, 51, 153);
            btnAdmin.FlatAppearance.BorderColor = Color.FromArgb(102, 51, 153);

            txtEmail.Focus();
        }

        private void BtnAdmin_Click(object sender, EventArgs e)
        {
            isMemberSelected = false;
            isAdminSelected = true;

            btnMember.BackColor = Color.White;
            btnMember.ForeColor = Color.FromArgb(102, 51, 153);
            btnMember.FlatAppearance.BorderColor = Color.FromArgb(102, 51, 153);

            btnAdmin.BackColor = Color.FromArgb(102, 51, 153);
            btnAdmin.ForeColor = Color.White;
            btnAdmin.FlatAppearance.BorderColor = Color.FromArgb(102, 51, 153);

            txtEmail.Focus();
        }

        private void BtnSignIn_Click(object sender, EventArgs e)
        {
            if (!isMemberSelected && !isAdminSelected)
            {
                MessageBox.Show("Please select a login type (Member or Admin).", "Login Type Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both email and password.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isMemberSelected)
            {
                // Member login - Validate from database
                if (DatabaseManager.ValidateMember(email, password))
                {
                    var memberInfo = DatabaseManager.GetMemberInfo(email);
                    if (memberInfo != null)
                    {
                        string memberName = memberInfo["FirstName"].ToString();
                        Form2 form2 = new Form2(memberName);
                        form2.Show();
                        this.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid member credentials. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            else if (isAdminSelected)
            {
                // Admin login - Validate from database
                if (DatabaseManager.ValidateAdmin(email, password))
                {
                    Form6 form6 = new Form6();
                    form6.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid admin credentials. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            // Open registration dialog
            RegistrationForm registrationForm = new RegistrationForm();
            if (registrationForm.ShowDialog(this) == DialogResult.OK)
            {
                // If registration is successful, show a message
                MessageBox.Show("Registration successful! You can now login.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Clear login fields
                txtEmail.Clear();
                txtPassword.Clear();
                ResetButtonStates();
            }
        }
    }
}