namespace Gym_Management_System
{
    partial class Form5
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblSubtitle;
        private FlowLayoutPanel pnlPlansContainer;
        private Panel pnlPaymentInfo;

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
            lblSubtitle = new Label();
            pnlPlansContainer = new FlowLayoutPanel();
            pnlPaymentInfo = new Panel();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(40, 40, 40);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(250, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "My Membership";

            // lblSubtitle
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 100, 100);
            lblSubtitle.Location = new Point(20, 60);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(250, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Manage your gym membership";

            // pnlPlansContainer
            pnlPlansContainer.AutoScroll = true;
            pnlPlansContainer.Location = new Point(20, 90);
            pnlPlansContainer.Name = "pnlPlansContainer";
            pnlPlansContainer.Size = new Size(920, 320);
            pnlPlansContainer.TabIndex = 2;
            pnlPlansContainer.WrapContents = true;

            // pnlPaymentInfo
            pnlPaymentInfo.BackColor = Color.FromArgb(250, 250, 250);
            pnlPaymentInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlPaymentInfo.Location = new Point(20, 420);
            pnlPaymentInfo.Name = "pnlPaymentInfo";
            pnlPaymentInfo.Size = new Size(920, 270);
            pnlPaymentInfo.TabIndex = 3;

            // Form5
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(960, 710);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(pnlPlansContainer);
            Controls.Add(pnlPaymentInfo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form5";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "My Membership - Gym Management System";
            Load += Form5_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}