using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Gym_Management_System
{
    public partial class Form4 : Form
    {
        private string selectedPaymentMethod = "";
        private Dictionary<string, (string cardType, string cardNumber, string expiryDate, string cardholderName)> paymentMethodDetails = 
            new Dictionary<string, (string, string, string, string)>();

        public Form4()
        {
            InitializeComponent();
            LoadPaymentMethods();
        }

        private void LoadPaymentMethods()
        {
            // Clear previous data
            paymentMethodDetails.Clear();
            
            // Add saved payment methods
            AddPaymentMethodCard("💳 Visa", "Visa", "4242", "12/25", "John Doe", "Expires: 12/25", "Primary", true);
            AddPaymentMethodCard("💳 Mastercard", "Mastercard", "5555", "08/24", "John Doe", "Expires: 08/24", "Secondary", false);
            AddPaymentMethodCard("🏦 Bank Account", "Bank", "6789", "N/A", "John Doe", "Active", "Backup", false);
        }

        private void AddPaymentMethodCard(string displayText, string cardType, string cardNumber, string expiryDate, string cardholderName, string expiry, string status, bool isPrimary)
        {
            // Store payment method details for editing
            string key = displayText;
            paymentMethodDetails[key] = (cardType, cardNumber, expiryDate, cardholderName);
            
            Panel pnlPayment = new Panel();
            pnlPayment.Width = 350;
            pnlPayment.Height = 140;
            pnlPayment.BackColor = Color.White;
            pnlPayment.BorderStyle = BorderStyle.FixedSingle;
            pnlPayment.Margin = new Padding(15);
            pnlPayment.Location = new Point(20 + (flpPaymentMethods.Controls.Count % 2) * 370, 20 + (flpPaymentMethods.Controls.Count / 2) * 160);

            // Card type and number
            Label lblCardType = new Label();
            lblCardType.Text = displayText;
            lblCardType.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCardType.ForeColor = Color.FromArgb(40, 40, 40);
            lblCardType.Location = new Point(15, 15);
            lblCardType.AutoSize = true;
            pnlPayment.Controls.Add(lblCardType);

            Label lblCardNumber = new Label();
            lblCardNumber.Text = "•••• •••• •••• " + cardNumber.Substring(Math.Max(0, cardNumber.Length - 4));
            lblCardNumber.Font = new Font("Segoe UI", 10F);
            lblCardNumber.ForeColor = Color.FromArgb(100, 100, 100);
            lblCardNumber.Location = new Point(15, 40);
            lblCardNumber.AutoSize = true;
            pnlPayment.Controls.Add(lblCardNumber);

            Label lblExpiry = new Label();
            lblExpiry.Text = expiry;
            lblExpiry.Font = new Font("Segoe UI", 9F);
            lblExpiry.ForeColor = Color.FromArgb(150, 150, 150);
            lblExpiry.Location = new Point(15, 60);
            lblExpiry.AutoSize = true;
            pnlPayment.Controls.Add(lblExpiry);

            // Status badge with better styling
            Panel pnlBadge = new Panel();
            pnlBadge.BackColor = isPrimary ? Color.FromArgb(102, 51, 153) : Color.FromArgb(100, 100, 100);
            pnlBadge.Location = new Point(300, 12);
            pnlBadge.Size = new Size(35, 25);
            pnlBadge.BorderStyle = BorderStyle.FixedSingle;

            Label lblStatus = new Label();
            lblStatus.Text = status;
            lblStatus.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(0, 0);
            lblStatus.Size = new Size(35, 25);
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            pnlBadge.Controls.Add(lblStatus);

            pnlPayment.Controls.Add(pnlBadge);

            // Action buttons
            Button btnSetPrimary = new Button();
            btnSetPrimary.Text = "Set Primary";
            btnSetPrimary.Width = 80;
            btnSetPrimary.Height = 30;
            btnSetPrimary.Location = new Point(15, 100);
            btnSetPrimary.Font = new Font("Segoe UI", 9F);
            btnSetPrimary.BackColor = Color.FromArgb(102, 51, 153);
            btnSetPrimary.ForeColor = Color.White;
            btnSetPrimary.FlatStyle = FlatStyle.Flat;
            btnSetPrimary.Enabled = !isPrimary;
            btnSetPrimary.Cursor = Cursors.Hand;
            btnSetPrimary.Click += (s, e) => SetPrimaryPayment(lblCardType.Text);
            pnlPayment.Controls.Add(btnSetPrimary);

            Button btnEdit = new Button();
            btnEdit.Text = "Edit";
            btnEdit.Width = 60;
            btnEdit.Height = 30;
            btnEdit.Location = new Point(110, 100);
            btnEdit.Font = new Font("Segoe UI", 9F);
            btnEdit.BackColor = Color.FromArgb(200, 200, 200);
            btnEdit.ForeColor = Color.FromArgb(40, 40, 40);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.Click += (s, e) => EditPaymentMethod(lblCardType.Text);
            pnlPayment.Controls.Add(btnEdit);

            Button btnRemove = new Button();
            btnRemove.Text = "Remove";
            btnRemove.Width = 70;
            btnRemove.Height = 30;
            btnRemove.Location = new Point(185, 100);
            btnRemove.Font = new Font("Segoe UI", 9F);
            btnRemove.BackColor = Color.FromArgb(255, 200, 200);
            btnRemove.ForeColor = Color.FromArgb(200, 0, 0);
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Cursor = Cursors.Hand;
            btnRemove.Click += (s, e) => RemovePaymentMethod(lblCardType.Text);
            pnlPayment.Controls.Add(btnRemove);

            pnlPayment.Click += (s, e) => SelectPaymentMethod(lblCardType.Text, pnlPayment);

            flpPaymentMethods.Controls.Add(pnlPayment);
        }

        private void SelectPaymentMethod(string method, Panel pnlCard)
        {
            // Remove previous selection highlight
            foreach (Control ctrl in flpPaymentMethods.Controls)
            {
                if (ctrl is Panel pnl)
                {
                    pnl.BorderStyle = BorderStyle.FixedSingle;
                }
            }

            // Highlight current selection
            pnlCard.BorderStyle = BorderStyle.Fixed3D;
            selectedPaymentMethod = method;
        }

        private void SetPrimaryPayment(string method)
        {
            MessageBox.Show($"{method} has been set as your primary payment method.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // Reload to update primary status
            flpPaymentMethods.Controls.Clear();
            LoadPaymentMethods();
        }

        private void EditPaymentMethod(string method)
        {
            // Get payment method details from dictionary
            if (paymentMethodDetails.ContainsKey(method))
            {
                var details = paymentMethodDetails[method];
                
                // Only allow editing for credit/debit cards (Visa, Mastercard, American Express, Discover)
                if (details.cardType != "Bank" && details.cardType != "GCash")
                {
                    EditPaymentMethodForm editForm = new EditPaymentMethodForm(
                        details.cardType,
                        details.cardNumber,
                        details.expiryDate,
                        details.cardholderName
                    );

                    if (editForm.ShowDialog(this) == DialogResult.OK)
                    {
                        MessageBox.Show(
                            $"Payment method updated successfully!\n\n" +
                            $"Card: {editForm.CardType}\n" +
                            $"Cardholder: {editForm.CardholderName}\n" +
                            $"Expiry: {editForm.ExpiryDate}",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        // Reload payment methods
                        flpPaymentMethods.Controls.Clear();
                        LoadPaymentMethods();
                    }
                }
                else
                {
                    MessageBox.Show(
                        "This payment method type cannot be edited.",
                        "Edit Payment",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show(
                    "Payment method details not found.",
                    "Edit Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void RemovePaymentMethod(string method)
        {
            DialogResult result = MessageBox.Show($"Are you sure you want to remove {method}?", "Confirm Removal", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                MessageBox.Show($"{method} has been removed.", "Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                flpPaymentMethods.Controls.Clear();
                LoadPaymentMethods();
            }
        }

        private void BtnAddPaymentMethod_Click(object sender, EventArgs e)
        {
            AddPaymentMethodForm addPaymentForm = new AddPaymentMethodForm();
            if (addPaymentForm.ShowDialog(this) == DialogResult.OK)
            {
                MessageBox.Show($"Payment method added successfully!\n\nCard: {addPaymentForm.CardType}\nCard Number: {addPaymentForm.CardNumber}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                flpPaymentMethods.Controls.Clear();
                LoadPaymentMethods();
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
