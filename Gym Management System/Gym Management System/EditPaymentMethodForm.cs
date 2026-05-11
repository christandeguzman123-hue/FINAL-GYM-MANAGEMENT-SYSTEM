using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

#pragma warning disable WFO1000

namespace Gym_Management_System
{
    public class EditPaymentMethodForm : Form
    {
        // Properties
        [Browsable(false)]
        public string CardholderName { get; set; }
        [Browsable(false)]
        public string CardNumber { get; set; }
        [Browsable(false)]
        public string CardType { get; set; }
        [Browsable(false)]
        public string ExpiryDate { get; set; }
        [Browsable(false)]
        public string CVV { get; set; }

        // Form controls
        private TextBox txtCardholderName;
        private TextBox txtCardNumber;
        private TextBox txtExpiryMonth;
        private TextBox txtExpiryYear;
        private TextBox txtCVV;

        public EditPaymentMethodForm(string cardType, string cardNumber, string expiryDate, string cardholderName)
        {
            CardType = cardType;
            CardNumber = cardNumber;
            ExpiryDate = expiryDate;
            CardholderName = cardholderName;

            // Form Load Event
            this.Load += Form_Load;
        }

        // FORM LOAD
        private void Form_Load(object sender, EventArgs e)
        {
            // Set form title
            this.Text = $"Edit Payment Method - {CardType}";

            // Create form controls
            CreateFormControls();

            // Populate existing data
            PopulateExistingData();
        }

        private void CreateFormControls()
        {
            this.Width = 450;
            this.Height = 400;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Title Label
            Label lblTitle = new Label();
            lblTitle.Text = $"Edit {CardType} Card";
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.AutoSize = true;
            this.Controls.Add(lblTitle);

            // Cardholder Name
            Label lblCardholderName = new Label();
            lblCardholderName.Text = "Cardholder Name:";
            lblCardholderName.Location = new Point(20, 60);
            lblCardholderName.AutoSize = true;
            this.Controls.Add(lblCardholderName);

            txtCardholderName = new TextBox();
            txtCardholderName.Name = "txtCardholderName";
            txtCardholderName.Location = new Point(20, 85);
            txtCardholderName.Width = 400;
            txtCardholderName.Height = 30;
            this.Controls.Add(txtCardholderName);

            // Card Number
            Label lblCardNumber = new Label();
            lblCardNumber.Text = "Card Number:";
            lblCardNumber.Location = new Point(20, 120);
            lblCardNumber.AutoSize = true;
            this.Controls.Add(lblCardNumber);

            txtCardNumber = new TextBox();
            txtCardNumber.Name = "txtCardNumber";
            txtCardNumber.Location = new Point(20, 145);
            txtCardNumber.Width = 400;
            txtCardNumber.Height = 30;
            txtCardNumber.KeyPress += TxtCardNumber_KeyPress;
            this.Controls.Add(txtCardNumber);

            // Expiry Date
            Label lblExpiryDate = new Label();
            lblExpiryDate.Text = "Expiry Date (MM/YY):";
            lblExpiryDate.Location = new Point(20, 180);
            lblExpiryDate.AutoSize = true;
            this.Controls.Add(lblExpiryDate);

            Panel pnlExpiry = new Panel();
            pnlExpiry.Location = new Point(20, 205);
            pnlExpiry.Width = 400;
            pnlExpiry.Height = 30;
            this.Controls.Add(pnlExpiry);

            txtExpiryMonth = new TextBox();
            txtExpiryMonth.Name = "txtExpiryMonth";
            txtExpiryMonth.Width = 40;
            txtExpiryMonth.Height = 30;
            txtExpiryMonth.MaxLength = 2;
            txtExpiryMonth.KeyPress += (s, e) => { if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back) e.Handled = true; };
            pnlExpiry.Controls.Add(txtExpiryMonth);

            Label lblSlash = new Label();
            lblSlash.Text = "/";
            lblSlash.Font = new Font("Segoe UI", 12F);
            lblSlash.Location = new Point(50, 5);
            lblSlash.AutoSize = true;
            pnlExpiry.Controls.Add(lblSlash);

            txtExpiryYear = new TextBox();
            txtExpiryYear.Name = "txtExpiryYear";
            txtExpiryYear.Location = new Point(70, 0);
            txtExpiryYear.Width = 40;
            txtExpiryYear.Height = 30;
            txtExpiryYear.MaxLength = 2;
            txtExpiryYear.KeyPress += (s, e) => { if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back) e.Handled = true; };
            pnlExpiry.Controls.Add(txtExpiryYear);

            // CVV
            Label lblCVV = new Label();
            lblCVV.Text = "CVV:";
            lblCVV.Location = new Point(20, 245);
            lblCVV.AutoSize = true;
            this.Controls.Add(lblCVV);

            txtCVV = new TextBox();
            txtCVV.Name = "txtCVV";
            txtCVV.Location = new Point(20, 270);
            txtCVV.Width = 100;
            txtCVV.Height = 30;
            txtCVV.MaxLength = 4;
            txtCVV.UseSystemPasswordChar = true;
            txtCVV.KeyPress += TxtCVV_KeyPress;
            this.Controls.Add(txtCVV);

            // Save Button
            Button btnSave = new Button();
            btnSave.Text = "Save Changes";
            btnSave.Width = 120;
            btnSave.Height = 35;
            btnSave.Location = new Point(150, 330);
            btnSave.Font = new Font("Segoe UI", 10F);
            btnSave.BackColor = Color.FromArgb(102, 51, 153);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            // Cancel Button
            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Width = 120;
            btnCancel.Height = 35;
            btnCancel.Location = new Point(280, 330);
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.BackColor = Color.FromArgb(200, 200, 200);
            btnCancel.ForeColor = Color.FromArgb(40, 40, 40);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += BtnCancel_Click;
            this.Controls.Add(btnCancel);
        }

        private void PopulateExistingData()
        {
            if (txtCardholderName != null)
                txtCardholderName.Text = CardholderName ?? "";

            if (txtCardNumber != null)
                txtCardNumber.Text = CardNumber ?? "";

            // Parse expiry date (MM/YY format)
            if (!string.IsNullOrEmpty(ExpiryDate) && ExpiryDate.Contains("/"))
            {
                var parts = ExpiryDate.Split('/');
                if (txtExpiryMonth != null && parts.Length > 0)
                    txtExpiryMonth.Text = parts[0];
                if (txtExpiryYear != null && parts.Length > 1)
                    txtExpiryYear.Text = parts[1];
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            CardholderName = txtCardholderName.Text.Trim();
            CardNumber = txtCardNumber.Text.Trim();
            ExpiryDate = txtExpiryMonth.Text + "/" + txtExpiryYear.Text;
            CVV = txtCVV.Text.Trim();

            MessageBox.Show(
                "Payment method updated successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private bool ValidateInputs()
        {
            if (txtCardholderName == null || txtCardNumber == null || txtExpiryMonth == null || txtExpiryYear == null || txtCVV == null)
                return false;

            // Cardholder Name
            if (string.IsNullOrWhiteSpace(txtCardholderName.Text))
            {
                ShowError("Please enter cardholder name.", txtCardholderName);
                return false;
            }

            // Card Number
            if (string.IsNullOrWhiteSpace(txtCardNumber.Text))
            {
                ShowError("Please enter card number.", txtCardNumber);
                return false;
            }

            if (!txtCardNumber.Text.All(char.IsDigit))
            {
                ShowError("Card number must contain digits only.", txtCardNumber);
                return false;
            }

            if (txtCardNumber.Text.Length < 13 || txtCardNumber.Text.Length > 19)
            {
                ShowError("Card number must be 13 to 19 digits.", txtCardNumber);
                return false;
            }

            // Expiry Month
            if (!int.TryParse(txtExpiryMonth.Text, out int month) || month < 1 || month > 12)
            {
                ShowError("Enter valid expiry month (01-12).", txtExpiryMonth);
                return false;
            }

            // Expiry Year
            if (!int.TryParse(txtExpiryYear.Text, out int year))
            {
                ShowError("Enter valid expiry year.", txtExpiryYear);
                return false;
            }

            year += 2000;

            if (year < DateTime.Now.Year)
            {
                ShowError("Card has expired.", txtExpiryYear);
                return false;
            }

            // CVV
            if (string.IsNullOrWhiteSpace(txtCVV.Text))
            {
                ShowError("Please enter CVV.", txtCVV);
                return false;
            }

            if (!txtCVV.Text.All(char.IsDigit))
            {
                ShowError("CVV must contain digits only.", txtCVV);
                return false;
            }

            if (txtCVV.Text.Length < 3 || txtCVV.Text.Length > 4)
            {
                ShowError("CVV must be 3 or 4 digits.", txtCVV);
                return false;
            }

            return true;
        }

        private void ShowError(string message, Control control)
        {
            MessageBox.Show(
                message,
                "Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            control.Focus();
        }

        private void TxtCardNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }

        private void TxtCVV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }
    }
}

#pragma warning restore WFO1000
