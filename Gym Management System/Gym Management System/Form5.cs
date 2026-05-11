using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Gym_Management_System
{
    public partial class Form5 : Form
    {
        private string currentPlan = "Premium"; // Current membership plan
        private string currentStatus = "Active";
        private string validUntil = "Jan 15, 2025";
        private decimal currentPrice = 79.00m;

        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            LoadMembershipPlans();
            LoadPaymentInformation();
        }

        private void LoadMembershipPlans()
        {
            // Clear existing panels
            pnlPlansContainer.Controls.Clear();

            // Define plans
            var plans = new[]
            {
                new { Name = "Basic", Price = 29m, Features = new[] { "Gym access", "Locker access", "2 classes per week" }, ButtonText = "Upgrade to Basic" },
                new { Name = "Standard", Price = 49m, Features = new[] { "All Basic features", "Unlimited classes", "Pool access" }, ButtonText = "Upgrade to Standard" },
                new { Name = "Premium", Price = 79m, Features = new[] { "All Standard features", "Personal trainer", "Spa & sauna access" }, ButtonText = "Current Plan" }
            };

            foreach (var plan in plans)
            {
                Panel pnlCard = CreatePlanCard(plan.Name, plan.Price, plan.Features, plan.ButtonText, plan.Name == currentPlan);
                pnlPlansContainer.Controls.Add(pnlCard);
            }
        }

        private Panel CreatePlanCard(string planName, decimal price, string[] features, string buttonText, bool isCurrent)
        {
            Panel pnlCard = new Panel();
            pnlCard.Width = 280;
            pnlCard.Height = isCurrent ? 320 : 280;
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Margin = new Padding(15);

            if (isCurrent)
            {
                // Add blue border for current plan
                pnlCard.BorderStyle = BorderStyle.Fixed3D;

                // Current plan header
                Panel pnlCurrentHeader = new Panel();
                pnlCurrentHeader.Width = pnlCard.Width;
                pnlCurrentHeader.Height = 35;
                pnlCurrentHeader.BackColor = Color.FromArgb(66, 133, 244);
                pnlCurrentHeader.Location = new Point(0, 0);

                Label lblCurrentBadge = new Label();
                lblCurrentBadge.Text = "Current Plan";
                lblCurrentBadge.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                lblCurrentBadge.ForeColor = Color.White;
                lblCurrentBadge.Location = new Point(10, 8);
                lblCurrentBadge.AutoSize = true;
                pnlCurrentHeader.Controls.Add(lblCurrentBadge);

                pnlCard.Controls.Add(pnlCurrentHeader);
            }

            // Plan name
            Label lblPlanName = new Label();
            lblPlanName.Text = planName;
            lblPlanName.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblPlanName.ForeColor = Color.FromArgb(40, 40, 40);
            lblPlanName.Location = new Point(15, isCurrent ? 45 : 15);
            lblPlanName.AutoSize = true;
            pnlCard.Controls.Add(lblPlanName);

            // Price
            Label lblPrice = new Label();
            lblPrice.Text = $"${price}";
            lblPrice.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblPrice.ForeColor = Color.FromArgb(40, 40, 40);
            lblPrice.Location = new Point(15, isCurrent ? 70 : 40);
            lblPrice.AutoSize = true;
            pnlCard.Controls.Add(lblPrice);

            Label lblPerMonth = new Label();
            lblPerMonth.Text = "/month";
            lblPerMonth.Font = new Font("Segoe UI", 10F);
            lblPerMonth.ForeColor = Color.FromArgb(100, 100, 100);
            lblPerMonth.Location = new Point(85, isCurrent ? 75 : 45);
            lblPerMonth.AutoSize = true;
            pnlCard.Controls.Add(lblPerMonth);

            // Features
            int yOffset = isCurrent ? 100 : 70;
            foreach (var feature in features)
            {
                Label lblFeature = new Label();
                lblFeature.Text = "✓ " + feature;
                lblFeature.Font = new Font("Segoe UI", 9F);
                lblFeature.ForeColor = Color.FromArgb(0, 150, 80);
                lblFeature.Location = new Point(15, yOffset);
                lblFeature.Width = 260;
                lblFeature.AutoSize = true;
                lblFeature.TextAlign = ContentAlignment.TopLeft;
                pnlCard.Controls.Add(lblFeature);
                yOffset += 25;
            }

            // Button
            Button btnAction = new Button();
            btnAction.Width = 240;
            btnAction.Height = 40;
            btnAction.Location = new Point(15, yOffset + 10);
            btnAction.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAction.FlatStyle = FlatStyle.Flat;
            btnAction.FlatAppearance.BorderSize = 0;
            btnAction.Cursor = Cursors.Hand;
            btnAction.Text = buttonText;

            if (isCurrent)
            {
                btnAction.BackColor = Color.FromArgb(66, 133, 244);
                btnAction.ForeColor = Color.White;
                btnAction.Enabled = false;
            }
            else
            {
                btnAction.BackColor = Color.FromArgb(66, 133, 244);
                btnAction.ForeColor = Color.White;
                btnAction.Click += (s, e) => UpgradePlan(planName);
            }

            pnlCard.Controls.Add(btnAction);

            return pnlCard;
        }

        private void LoadPaymentInformation()
        {
            pnlPaymentInfo.Controls.Clear();

            // Payment Information Title
            Label lblPaymentTitle = new Label();
            lblPaymentTitle.Text = "Payment Information";
            lblPaymentTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPaymentTitle.ForeColor = Color.FromArgb(40, 40, 40);
            lblPaymentTitle.Location = new Point(15, 15);
            lblPaymentTitle.AutoSize = true;
            pnlPaymentInfo.Controls.Add(lblPaymentTitle);

            // Payment method card
            Panel pnlPaymentMethod = new Panel();
            pnlPaymentMethod.Width = pnlPaymentInfo.Width - 30;
            pnlPaymentMethod.Height = 70;
            pnlPaymentMethod.BackColor = Color.FromArgb(245, 245, 245);
            pnlPaymentMethod.BorderStyle = BorderStyle.FixedSingle;
            pnlPaymentMethod.Location = new Point(15, 50);

            Label lblCardIcon = new Label();
            lblCardIcon.Text = "💳";
            lblCardIcon.Font = new Font("Segoe UI", 16F);
            lblCardIcon.Location = new Point(15, 18);
            lblCardIcon.AutoSize = true;
            pnlPaymentMethod.Controls.Add(lblCardIcon);

            Label lblCardInfo = new Label();
            lblCardInfo.Text = "Visa ending in 4242";
            lblCardInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardInfo.ForeColor = Color.FromArgb(40, 40, 40);
            lblCardInfo.Location = new Point(60, 15);
            lblCardInfo.AutoSize = true;
            pnlPaymentMethod.Controls.Add(lblCardInfo);

            Label lblExpiry = new Label();
            lblExpiry.Text = "Expires 12/2025";
            lblExpiry.Font = new Font("Segoe UI", 9F);
            lblExpiry.ForeColor = Color.FromArgb(100, 100, 100);
            lblExpiry.Location = new Point(60, 35);
            lblExpiry.AutoSize = true;
            pnlPaymentMethod.Controls.Add(lblExpiry);

            LinkLabel lnkEdit = new LinkLabel();
            lnkEdit.Text = "Edit";
            lnkEdit.Font = new Font("Segoe UI", 9F);
            lnkEdit.Location = new Point(pnlPaymentInfo.Width - 65, 25);
            lnkEdit.AutoSize = true;
            lnkEdit.LinkClicked += (s, e) => EditPaymentMethod();
            pnlPaymentMethod.Controls.Add(lnkEdit);

            pnlPaymentInfo.Controls.Add(pnlPaymentMethod);

            // Next billing date card
            Panel pnlBillingDate = new Panel();
            pnlBillingDate.Width = pnlPaymentInfo.Width - 30;
            pnlBillingDate.Height = 70;
            pnlBillingDate.BackColor = Color.FromArgb(245, 245, 245);
            pnlBillingDate.BorderStyle = BorderStyle.FixedSingle;
            pnlBillingDate.Location = new Point(15, 130);

            Label lblDateIcon = new Label();
            lblDateIcon.Text = "📅";
            lblDateIcon.Font = new Font("Segoe UI", 16F);
            lblDateIcon.Location = new Point(15, 18);
            lblDateIcon.AutoSize = true;
            pnlBillingDate.Controls.Add(lblDateIcon);

            Label lblBillingLabel = new Label();
            lblBillingLabel.Text = "Next billing date";
            lblBillingLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBillingLabel.ForeColor = Color.FromArgb(40, 40, 40);
            lblBillingLabel.Location = new Point(60, 15);
            lblBillingLabel.AutoSize = true;
            pnlBillingDate.Controls.Add(lblBillingLabel);

            Label lblBillingDate = new Label();
            lblBillingDate.Text = "January 15, 2025";
            lblBillingDate.Font = new Font("Segoe UI", 9F);
            lblBillingDate.ForeColor = Color.FromArgb(100, 100, 100);
            lblBillingDate.Location = new Point(60, 35);
            lblBillingDate.AutoSize = true;
            pnlBillingDate.Controls.Add(lblBillingDate);

            Label lblAmount = new Label();
            lblAmount.Text = "$" + currentPrice.ToString("F2");
            lblAmount.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAmount.ForeColor = Color.FromArgb(40, 40, 40);
            lblAmount.Location = new Point(pnlPaymentInfo.Width - 85, 22);
            lblAmount.AutoSize = true;
            pnlBillingDate.Controls.Add(lblAmount);

            pnlPaymentInfo.Controls.Add(pnlBillingDate);

            // Cancel Membership Button
            Button btnCancel = new Button();
            btnCancel.Width = pnlPaymentInfo.Width - 30;
            btnCancel.Height = 40;
            btnCancel.Location = new Point(15, 210);
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.BackColor = Color.FromArgb(240, 240, 240);
            btnCancel.ForeColor = Color.FromArgb(100, 100, 100);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Text = "Cancel Membership";
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => CancelMembership();
            pnlPaymentInfo.Controls.Add(btnCancel);
        }

        private void UpgradePlan(string planName)
        {
            DialogResult result = MessageBox.Show($"Upgrade to {planName} plan?", "Confirm Upgrade", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                currentPlan = planName;
                MessageBox.Show($"Successfully upgraded to {planName} plan!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMembershipPlans();
            }
        }

        private void EditPaymentMethod()
        {
            MessageBox.Show("Edit payment method feature coming soon!", "Edit Payment", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CancelMembership()
        {
            DialogResult result = MessageBox.Show("Are you sure you want to cancel your membership? This action cannot be undone.", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Your membership has been cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }
    }
}
