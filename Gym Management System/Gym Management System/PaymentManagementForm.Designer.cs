namespace Gym_Management_System
{
    partial class PaymentManagementForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // Main panel
            Panel pnlMain = new Panel();
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.BackColor = Color.White;
            pnlMain.Padding = new Padding(20);

            // Title
            Label lblTitle = new Label();
            lblTitle.Text = "Payment Management";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(102, 51, 153);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(400, 40);
            lblTitle.Name = "lblTitle";

            // Member selection panel
            Panel pnlMemberSelection = new Panel();
            pnlMemberSelection.Location = new Point(20, 70);
            pnlMemberSelection.Size = new Size(500, 80);
            pnlMemberSelection.BorderStyle = BorderStyle.FixedSingle;
            pnlMemberSelection.BackColor = Color.FromArgb(245, 245, 245);

            Label lblSelectMember = new Label();
            lblSelectMember.Text = "Select Member:";
            lblSelectMember.Location = new Point(10, 10);
            lblSelectMember.Size = new Size(150, 25);
            lblSelectMember.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            ComboBox cmbMembers = new ComboBox();
            cmbMembers.Location = new Point(10, 35);
            cmbMembers.Size = new Size(470, 25);
            cmbMembers.Name = "cmbMembers";
            cmbMembers.DropDownStyle = ComboBoxStyle.DropDown;
            cmbMembers.SelectedIndexChanged += CmbMembers_SelectedIndexChanged;

            pnlMemberSelection.Controls.Add(lblSelectMember);
            pnlMemberSelection.Controls.Add(cmbMembers);

            // Payment history section
            Label lblPaymentHistory = new Label();
            lblPaymentHistory.Text = "Payment History";
            lblPaymentHistory.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPaymentHistory.Location = new Point(20, 160);
            lblPaymentHistory.Size = new Size(200, 25);
            lblPaymentHistory.ForeColor = Color.FromArgb(102, 51, 153);

            DataGridView dgvPaymentHistory = new DataGridView();
            dgvPaymentHistory.Location = new Point(20, 190);
            dgvPaymentHistory.Size = new Size(800, 250);
            dgvPaymentHistory.Name = "dgvPaymentHistory";
            dgvPaymentHistory.AllowUserToAddRows = false;
            dgvPaymentHistory.AllowUserToDeleteRows = false;
            dgvPaymentHistory.ReadOnly = true;
            dgvPaymentHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // Payment processing section
            Panel pnlPayment = new Panel();
            pnlPayment.Location = new Point(20, 450);
            pnlPayment.Size = new Size(800, 200);
            pnlPayment.BorderStyle = BorderStyle.FixedSingle;
            pnlPayment.BackColor = Color.FromArgb(245, 245, 245);

            Label lblPaymentInfo = new Label();
            lblPaymentInfo.Text = "Process New Payment";
            lblPaymentInfo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPaymentInfo.Location = new Point(10, 10);
            lblPaymentInfo.Size = new Size(200, 25);
            lblPaymentInfo.ForeColor = Color.FromArgb(102, 51, 153);

            Label lblAmount = new Label();
            lblAmount.Text = "Amount ($):";
            lblAmount.Location = new Point(10, 40);
            lblAmount.Size = new Size(120, 25);
            lblAmount.Font = new Font("Segoe UI", 10F);

            TextBox txtAmount = new TextBox();
            txtAmount.Location = new Point(140, 40);
            txtAmount.Size = new Size(150, 25);
            txtAmount.Name = "txtAmount";
            txtAmount.KeyPress += TxtAmount_KeyPress;

            Label lblPaymentMethod = new Label();
            lblPaymentMethod.Text = "Payment Type:";
            lblPaymentMethod.Location = new Point(10, 75);
            lblPaymentMethod.Size = new Size(120, 25);
            lblPaymentMethod.Font = new Font("Segoe UI", 10F);

            ComboBox cmbPaymentMethod = new ComboBox();
            cmbPaymentMethod.Location = new Point(140, 75);
            cmbPaymentMethod.Size = new Size(150, 25);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;

            Button btnProcess = new Button();
            btnProcess.Text = "Process Payment";
            btnProcess.Location = new Point(320, 55);
            btnProcess.Size = new Size(150, 40);
            btnProcess.Name = "btnProcess";
            btnProcess.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnProcess.BackColor = Color.FromArgb(102, 51, 153);
            btnProcess.ForeColor = Color.White;
            btnProcess.Click += BtnProcess_Click;

            // Total paid section
            Label lblTotalPaidLabel = new Label();
            lblTotalPaidLabel.Text = "Total Paid:";
            lblTotalPaidLabel.Location = new Point(500, 40);
            lblTotalPaidLabel.Size = new Size(100, 25);
            lblTotalPaidLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            Label lblTotalPaid = new Label();
            lblTotalPaid.Text = "$0.00";
            lblTotalPaid.Location = new Point(610, 40);
            lblTotalPaid.Size = new Size(150, 25);
            lblTotalPaid.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotalPaid.ForeColor = Color.FromArgb(0, 150, 0);
            lblTotalPaid.Name = "lblTotalPaid";

            pnlPayment.Controls.Add(lblPaymentInfo);
            pnlPayment.Controls.Add(lblAmount);
            pnlPayment.Controls.Add(txtAmount);
            pnlPayment.Controls.Add(lblPaymentMethod);
            pnlPayment.Controls.Add(cmbPaymentMethod);
            pnlPayment.Controls.Add(btnProcess);
            pnlPayment.Controls.Add(lblTotalPaidLabel);
            pnlPayment.Controls.Add(lblTotalPaid);

            // Button panel
            Panel pnlButtons = new Panel();
            pnlButtons.Location = new Point(20, 660);
            pnlButtons.Size = new Size(800, 50);

            Button btnBack = new Button();
            btnBack.Text = "Back";
            btnBack.Location = new Point(650, 5);
            btnBack.Size = new Size(140, 40);
            btnBack.Name = "btnBack";
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBack.BackColor = Color.FromArgb(200, 200, 200);
            btnBack.ForeColor = Color.White;
            btnBack.Click += BtnBack_Click;

            pnlButtons.Controls.Add(btnBack);

            // Add controls to main panel
            pnlMain.Controls.Add(lblTitle);
            pnlMain.Controls.Add(pnlMemberSelection);
            pnlMain.Controls.Add(lblPaymentHistory);
            pnlMain.Controls.Add(dgvPaymentHistory);
            pnlMain.Controls.Add(pnlPayment);
            pnlMain.Controls.Add(pnlButtons);

            // Form settings
            this.ClientSize = new Size(900, 750);
            this.Controls.Add(pnlMain);
            this.Name = "PaymentManagementForm";
            this.Text = "Payment Management";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Load += PaymentManagementForm_Load;

            // Store control references
            this.cmbMembers = cmbMembers;
            this.dgvPaymentHistory = dgvPaymentHistory;
            this.txtAmount = txtAmount;
            this.cmbPaymentMethod = cmbPaymentMethod;
            this.btnProcess = btnProcess;
            this.btnBack = btnBack;
            this.lblTotalPaid = lblTotalPaid;
            this.lblTitle = lblTitle;
        }

        private ComboBox cmbMembers;
        private DataGridView dgvPaymentHistory;
        private TextBox txtAmount;
        private ComboBox cmbPaymentMethod;
        private Button btnProcess;
        private Button btnBack;
        private Label lblTotalPaid;
        private Label lblTitle;
    }
}
