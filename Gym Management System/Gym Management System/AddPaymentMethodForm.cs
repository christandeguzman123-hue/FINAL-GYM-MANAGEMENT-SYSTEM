using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Gym_Management_System
{
    public partial class AddPaymentMethodForm : Form
    {
        // Properties
        public string CardholderName { get; private set; }
        public string CardNumber { get; private set; }
        public string CardType { get; private set; }
        public string ExpiryDate { get; private set; }
        public string CVV { get; private set; }

        public AddPaymentMethodForm()
        {
            InitializeComponent();

            // Form Load Event
            this.Load += Form5_Load;
        }

        // FORM LOAD
        private void Form5_Load(object sender, EventArgs e)
        {
            // Populate Card Types
            cmbCardType.Items.Clear();

            cmbCardType.Items.Add("Visa");
            cmbCardType.Items.Add("Mastercard");
            cmbCardType.Items.Add("American Express");
            cmbCardType.Items.Add("Discover");
            cmbCardType.Items.Add("GCash");

            cmbCardType.SelectedIndex = 0;
            
            // Add event to handle payment type changes
            cmbCardType.SelectedIndexChanged += CmbCardType_SelectedIndexChanged;
        }
        
        // PAYMENT TYPE CHANGE
        private void CmbCardType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedType = cmbCardType.SelectedItem?.ToString() ?? "";
            
            if (selectedType == "GCash")
            {
                // For GCash, hide expiry and CVV fields
                if (Controls.ContainsKey("lblExpiryDate")) Controls["lblExpiryDate"].Visible = false;
                if (Controls.ContainsKey("txtExpiryMonth")) Controls["txtExpiryMonth"].Visible = false;
                if (Controls.ContainsKey("lblExpirySlash")) Controls["lblExpirySlash"].Visible = false;
                if (Controls.ContainsKey("txtExpiryYear")) Controls["txtExpiryYear"].Visible = false;
                if (Controls.ContainsKey("lblCVV")) Controls["lblCVV"].Visible = false;
                if (Controls.ContainsKey("txtCVV")) Controls["txtCVV"].Visible = false;
                
                // Update card number label for GCash
                if (Controls.ContainsKey("lblCardNumber")) Controls["lblCardNumber"].Text = "GCash Account Number/Mobile Number";
            }
            else
            {
                // For credit cards, show all fields
                if (Controls.ContainsKey("lblExpiryDate")) Controls["lblExpiryDate"].Visible = true;
                if (Controls.ContainsKey("txtExpiryMonth")) Controls["txtExpiryMonth"].Visible = true;
                if (Controls.ContainsKey("lblExpirySlash")) Controls["lblExpirySlash"].Visible = true;
                if (Controls.ContainsKey("txtExpiryYear")) Controls["txtExpiryYear"].Visible = true;
                if (Controls.ContainsKey("lblCVV")) Controls["lblCVV"].Visible = true;
                if (Controls.ContainsKey("txtCVV")) Controls["txtCVV"].Visible = true;
                
                // Reset card number label
                if (Controls.ContainsKey("lblCardNumber")) Controls["lblCardNumber"].Text = "Card Number";
            }
        }

        // SAVE BUTTON
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            CardholderName = txtCardholderName.Text.Trim();
            CardNumber = txtCardNumber.Text.Trim();
            CardType = cmbCardType.SelectedItem.ToString();
            
            // Set expiry and CVV based on payment type
            if (CardType == "GCash")
            {
                ExpiryDate = "N/A"; // GCash doesn't have expiry
                CVV = "N/A";       // GCash doesn't have CVV
            }
            else
            {
                ExpiryDate = txtExpiryMonth.Text + "/" + txtExpiryYear.Text;
                CVV = txtCVV.Text.Trim();
            }

            MessageBox.Show(
                $"Payment method ({CardType}) added successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        // CANCEL BUTTON
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // VALIDATION
        private bool ValidateInputs()
        {
            string selectedType = cmbCardType.SelectedItem?.ToString() ?? "";
            
            // Cardholder Name
            if (string.IsNullOrWhiteSpace(txtCardholderName.Text))
            {
                ShowError("Please enter cardholder name.", txtCardholderName);
                return false;
            }

            // Account/Card Number
            if (string.IsNullOrWhiteSpace(txtCardNumber.Text))
            {
                ShowError($"Please enter {(selectedType == "GCash" ? "GCash account number" : "card number")}.", txtCardNumber);
                return false;
            }

            // Payment Type
            if (cmbCardType.SelectedIndex < 0)
            {
                ShowError("Please select payment type.", cmbCardType);
                return false;
            }

            // GCash Validation
            if (selectedType == "GCash")
            {
                // GCash account number can be phone (09XXXXXXXXX) or account ID (digits)
                if (!txtCardNumber.Text.All(char.IsDigit) && !txtCardNumber.Text.StartsWith("09"))
                {
                    ShowError("GCash account must be a valid mobile number (09XXXXXXXXX) or account ID.", txtCardNumber);
                    return false;
                }

                if (txtCardNumber.Text.Length < 10)
                {
                    ShowError("GCash account number must be at least 10 digits.", txtCardNumber);
                    return false;
                }
                
                return true; // Skip card-specific validations for GCash
            }

            // Credit Card Validation
            // Digits only
            if (!txtCardNumber.Text.All(char.IsDigit))
            {
                ShowError("Card number must contain digits only.", txtCardNumber);
                return false;
            }

            // Length Validation
            if (txtCardNumber.Text.Length < 13 ||
                txtCardNumber.Text.Length > 19)
            {
                ShowError("Card number must be 13 to 19 digits.", txtCardNumber);
                return false;
            }

            // Expiry Month
            if (!int.TryParse(txtExpiryMonth.Text, out int month) ||
                month < 1 || month > 12)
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

            // Convert YY to YYYY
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

            if (txtCVV.Text.Length < 3 ||
                txtCVV.Text.Length > 4)
            {
                ShowError("CVV must be 3 or 4 digits.", txtCVV);
                return false;
            }

            return true;
        }

        // ERROR MESSAGE
        private void ShowError(string message, Control control)
        {
            MessageBox.Show(
                message,
                "Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            control.Focus();
        }

        // CARD NUMBER KEYPRESS
        private void TxtCardNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only digits and backspace
            if (!char.IsDigit(e.KeyChar) &&
                e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        // CVV KEYPRESS
        private void TxtCVV_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only digits and backspace
            if (!char.IsDigit(e.KeyChar) &&
                e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }
    }
}