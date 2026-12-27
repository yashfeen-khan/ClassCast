namespace ClassCast.Capture
{
    partial class ScreenSharePanel
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnShare = new Button();
            btnStop = new Button();
            lblStatus = new Label();
            cmbSource = new ComboBox();
            SuspendLayout();
            // 
            // btnShare
            // 
            btnShare.Location = new Point(18, 17);
            btnShare.Name = "btnShare";
            btnShare.Size = new Size(209, 54);
            btnShare.TabIndex = 0;
            btnShare.Text = "Share Screen";
            btnShare.UseVisualStyleBackColor = true;
            btnShare.Click += btnShare_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(296, 17);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(203, 54);
            btnStop.TabIndex = 1;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(212, 126);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(107, 25);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Not Sharing";
            // 
            // cmbSource
            // 
            cmbSource.FormattingEnabled = true;
            cmbSource.Location = new Point(71, 183);
            cmbSource.Name = "cmbSource";
            cmbSource.Size = new Size(375, 33);
            cmbSource.TabIndex = 3;
            // 
            // ScreenSharePanel
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(cmbSource);
            Controls.Add(lblStatus);
            Controls.Add(btnStop);
            Controls.Add(btnShare);
            Name = "ScreenSharePanel";
            Size = new Size(528, 300);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnShare;
        private Button btnStop;
        private Label lblStatus;
        private ComboBox cmbSource;
    }
}
