namespace ClassCast
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            btnCreateClass = new Button();
            lblCode = new Label();
            btnEndClass = new Button();
            lblAddress = new Label();
            pnlTop = new Panel();
            lblLogo = new Label();
            btnAnnounce = new Button();
            quizBtn = new Button();
            lblTitle = new Label();
            lblCount = new Label();
            lstStudents = new ListBox();
            pnlTop.SuspendLayout();
            SuspendLayout();
            // 
            // btnCreateClass
            // 
            btnCreateClass.Location = new Point(789, 152);
            btnCreateClass.Name = "btnCreateClass";
            btnCreateClass.Size = new Size(228, 74);
            btnCreateClass.TabIndex = 0;
            btnCreateClass.Text = "Create Class";
            btnCreateClass.UseVisualStyleBackColor = true;
            btnCreateClass.Click += BtnCreateClass_Click;
            // 
            // lblCode
            // 
            lblCode.AutoSize = true;
            lblCode.ForeColor = SystemColors.ButtonHighlight;
            lblCode.Location = new Point(814, 268);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(125, 30);
            lblCode.TabIndex = 1;
            lblCode.Text = "No class yet";
            // 
            // btnEndClass
            // 
            btnEndClass.ForeColor = SystemColors.ButtonHighlight;
            btnEndClass.Location = new Point(1554, 9);
            btnEndClass.Name = "btnEndClass";
            btnEndClass.Size = new Size(179, 49);
            btnEndClass.TabIndex = 2;
            btnEndClass.Text = "End Class";
            btnEndClass.UseVisualStyleBackColor = true;
            btnEndClass.Click += BtnEndClass_Click;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.ForeColor = Color.Snow;
            lblAddress.Location = new Point(805, 351);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(152, 30);
            lblAddress.TabIndex = 3;
            lblAddress.Text = "No address yet";
            lblAddress.Click += LblAddress_Click;
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(lblLogo);
            pnlTop.Controls.Add(btnAnnounce);
            pnlTop.Controls.Add(quizBtn);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(btnEndClass);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1745, 64);
            pnlTop.TabIndex = 4;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Location = new Point(32, 23);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(38, 30);
            lblLogo.TabIndex = 5;
            lblLogo.Text = "CC";
            // 
            // btnAnnounce
            // 
            btnAnnounce.ForeColor = SystemColors.ButtonHighlight;
            btnAnnounce.Location = new Point(1113, 14);
            btnAnnounce.Name = "btnAnnounce";
            btnAnnounce.Size = new Size(226, 39);
            btnAnnounce.TabIndex = 5;
            btnAnnounce.Text = "Send Announcement";
            btnAnnounce.UseVisualStyleBackColor = true;
            // 
            // quizBtn
            // 
            quizBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            quizBtn.ForeColor = SystemColors.ButtonHighlight;
            quizBtn.Location = new Point(1360, 14);
            quizBtn.Name = "quizBtn";
            quizBtn.Size = new Size(127, 39);
            quizBtn.TabIndex = 6;
            quizBtn.Text = "Start Quiz";
            quizBtn.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(76, 23);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(100, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ClassCast";
            lblTitle.Click += Label1_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(70, 105);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(68, 30);
            lblCount.TabIndex = 5;
            lblCount.Text = "label1";
            // 
            // lstStudents
            // 
            lstStudents.FormattingEnabled = true;
            lstStudents.Location = new Point(80, 168);
            lstStudents.Name = "lstStudents";
            lstStudents.Size = new Size(204, 144);
            lstStudents.TabIndex = 6;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(49, 44, 81);
            ClientSize = new Size(1745, 630);
            Controls.Add(lstStudents);
            Controls.Add(lblCount);
            Controls.Add(pnlTop);
            Controls.Add(lblAddress);
            Controls.Add(lblCode);
            Controls.Add(btnCreateClass);
            Margin = new Padding(4);
            MinimumSize = new Size(1000, 650);
            Name = "MainForm";
            Text = "ClassCast";
            Load += MainForm_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCreateClass;
        private Label lblCode;
        private Button btnEndClass;
        private Label lblAddress;
        private Panel pnlTop;
        private Label lblTitle;
        private Button btnAnnounce;
        private Button quizBtn;
        private Label lblLogo;
        private Label lblCount;
        private ListBox lstStudents;
    }
}
