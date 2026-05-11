namespace Gym_Management_System
{
    partial class Form8
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Label lblClassesTitle;
        private Button btnAddClass;
        private Button btnBack;
        private FlowLayoutPanel pnlClassesContainer;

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
            lblClassesTitle = new Label();
            btnAddClass = new Button();
            btnBack = new Button();
            pnlClassesContainer = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // lblClassesTitle
            // 
            lblClassesTitle.AutoSize = true;
            lblClassesTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblClassesTitle.ForeColor = Color.FromArgb(50, 50, 50);
            lblClassesTitle.Location = new Point(20, 20);
            lblClassesTitle.Name = "lblClassesTitle";
            lblClassesTitle.Size = new Size(121, 45);
            lblClassesTitle.TabIndex = 0;
            lblClassesTitle.Text = "Classes";
            // 
            // btnAddClass
            // 
            btnAddClass.BackColor = Color.FromArgb(102, 51, 153);
            btnAddClass.Cursor = Cursors.Hand;
            btnAddClass.FlatAppearance.BorderSize = 0;
            btnAddClass.FlatStyle = FlatStyle.Flat;
            btnAddClass.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddClass.ForeColor = Color.White;
            btnAddClass.Location = new Point(849, 20);
            btnAddClass.Name = "btnAddClass";
            btnAddClass.Size = new Size(120, 40);
            btnAddClass.TabIndex = 1;
            btnAddClass.Text = "+ Add Class";
            btnAddClass.UseVisualStyleBackColor = false;
            btnAddClass.Click += BtnAddClass_Click;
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
            btnBack.TabIndex = 2;
            btnBack.Text = "←";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += BtnBack_Click;
            // 
            // pnlClassesContainer
            // 
            pnlClassesContainer.AutoScroll = true;
            pnlClassesContainer.BackColor = Color.White;
            pnlClassesContainer.Location = new Point(20, 80);
            pnlClassesContainer.Name = "pnlClassesContainer";
            pnlClassesContainer.Size = new Size(949, 493);
            pnlClassesContainer.TabIndex = 3;
            pnlClassesContainer.FlowDirection = FlowDirection.LeftToRight;
            pnlClassesContainer.WrapContents = true;
            // 
            // Form8
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(989, 593);
            Controls.Add(pnlClassesContainer);
            Controls.Add(btnBack);
            Controls.Add(btnAddClass);
            Controls.Add(lblClassesTitle);
            Name = "Form8";
            Text = "Classes Management";
            Load += Form8_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}