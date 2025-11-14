namespace sftp_downloader
{
    partial class Form1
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
            txtHost = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtUsername = new TextBox();
            label3 = new Label();
            txtPassword = new TextBox();
            label4 = new Label();
            txtRtdDestination = new TextBox();
            label5 = new Label();
            txtDapDestination = new TextBox();
            btnStart = new Button();
            txtLog = new TextBox();
            txtRtdDemandGenDestination = new TextBox();
            txtDapDemandGenDestination = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            txtOpresDap = new TextBox();
            label12 = new Label();
            txtOpresHap = new TextBox();
            label13 = new Label();
            txtOpresRtd = new TextBox();
            SuspendLayout();
            // 
            // txtHost
            // 
            txtHost.Location = new Point(99, 12);
            txtHost.Name = "txtHost";
            txtHost.Size = new Size(272, 23);
            txtHost.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 16);
            label1.Name = "label1";
            label1.Size = new Size(32, 15);
            label1.TabIndex = 1;
            label1.Text = "Host";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 45);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 3;
            label2.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(99, 41);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(272, 23);
            txtUsername.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 73);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 5;
            label3.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(99, 69);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '@';
            txtPassword.Size = new Size(272, 23);
            txtPassword.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 116);
            label4.Name = "label4";
            label4.Size = new Size(138, 15);
            label4.TabIndex = 7;
            label4.Text = "Demand RTD Destination";
            // 
            // txtRtdDestination
            // 
            txtRtdDestination.Location = new Point(99, 137);
            txtRtdDestination.Name = "txtRtdDestination";
            txtRtdDestination.Size = new Size(557, 23);
            txtRtdDestination.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(16, 219);
            label5.Name = "label5";
            label5.Size = new Size(141, 15);
            label5.TabIndex = 9;
            label5.Text = "Demand DAP Destination";
            // 
            // txtDapDestination
            // 
            txtDapDestination.Location = new Point(99, 239);
            txtDapDestination.Name = "txtDapDestination";
            txtDapDestination.Size = new Size(557, 23);
            txtDapDestination.TabIndex = 8;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(552, 605);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(104, 31);
            btnStart.TabIndex = 10;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += button1_Click;
            // 
            // txtLog
            // 
            txtLog.Location = new Point(16, 448);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.Size = new Size(640, 151);
            txtLog.TabIndex = 11;
            // 
            // txtRtdDemandGenDestination
            // 
            txtRtdDemandGenDestination.Location = new Point(99, 166);
            txtRtdDemandGenDestination.Name = "txtRtdDemandGenDestination";
            txtRtdDemandGenDestination.Size = new Size(557, 23);
            txtRtdDemandGenDestination.TabIndex = 12;
            // 
            // txtDapDemandGenDestination
            // 
            txtDapDemandGenDestination.Location = new Point(99, 268);
            txtDapDemandGenDestination.Name = "txtDapDemandGenDestination";
            txtDapDemandGenDestination.Size = new Size(557, 23);
            txtDapDemandGenDestination.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(24, 142);
            label6.Name = "label6";
            label6.Size = new Size(52, 15);
            label6.TabIndex = 14;
            label6.Text = "Demand";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(24, 170);
            label7.Name = "label7";
            label7.Size = new Size(28, 15);
            label7.TabIndex = 15;
            label7.Text = "Gen";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(24, 270);
            label8.Name = "label8";
            label8.Size = new Size(28, 15);
            label8.TabIndex = 17;
            label8.Text = "Gen";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(24, 242);
            label9.Name = "label9";
            label9.Size = new Size(52, 15);
            label9.TabIndex = 16;
            label9.Text = "Demand";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(16, 315);
            label10.Name = "label10";
            label10.Size = new Size(96, 15);
            label10.TabIndex = 18;
            label10.Text = "OPRES Summary";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(24, 342);
            label11.Name = "label11";
            label11.Size = new Size(30, 15);
            label11.TabIndex = 20;
            label11.Text = "DAP";
            // 
            // txtOpresDap
            // 
            txtOpresDap.Location = new Point(99, 340);
            txtOpresDap.Name = "txtOpresDap";
            txtOpresDap.Size = new Size(557, 23);
            txtOpresDap.TabIndex = 19;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(24, 371);
            label12.Name = "label12";
            label12.Size = new Size(31, 15);
            label12.TabIndex = 22;
            label12.Text = "HAP";
            // 
            // txtOpresHap
            // 
            txtOpresHap.Location = new Point(99, 369);
            txtOpresHap.Name = "txtOpresHap";
            txtOpresHap.Size = new Size(557, 23);
            txtOpresHap.TabIndex = 21;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(24, 400);
            label13.Name = "label13";
            label13.Size = new Size(27, 15);
            label13.TabIndex = 24;
            label13.Text = "RTD";
            // 
            // txtOpresRtd
            // 
            txtOpresRtd.Location = new Point(99, 398);
            txtOpresRtd.Name = "txtOpresRtd";
            txtOpresRtd.Size = new Size(557, 23);
            txtOpresRtd.TabIndex = 23;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(675, 650);
            Controls.Add(label13);
            Controls.Add(txtOpresRtd);
            Controls.Add(label12);
            Controls.Add(txtOpresHap);
            Controls.Add(label11);
            Controls.Add(txtOpresDap);
            Controls.Add(label10);
            Controls.Add(label8);
            Controls.Add(label9);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(txtDapDemandGenDestination);
            Controls.Add(txtRtdDemandGenDestination);
            Controls.Add(txtLog);
            Controls.Add(btnStart);
            Controls.Add(label5);
            Controls.Add(txtDapDestination);
            Controls.Add(label4);
            Controls.Add(txtRtdDestination);
            Controls.Add(label3);
            Controls.Add(txtPassword);
            Controls.Add(label2);
            Controls.Add(txtUsername);
            Controls.Add(label1);
            Controls.Add(txtHost);
            MaximizeBox = false;
            MinimumSize = new Size(493, 566);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SFTP File Downloader";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtHost;
        private Label label1;
        private Label label2;
        private TextBox txtUsername;
        private Label label3;
        private TextBox txtPassword;
        private Label label4;
        private TextBox txtRtdDestination;
        private Label label5;
        private TextBox txtDapDestination;
        private Button btnStart;
        private TextBox txtLog;
        private TextBox txtRtdDemandGenDestination;
        private TextBox txtDapDemandGenDestination;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private TextBox txtOpresDap;
        private Label label12;
        private TextBox txtOpresHap;
        private Label label13;
        private TextBox txtOpresRtd;
    }
}
