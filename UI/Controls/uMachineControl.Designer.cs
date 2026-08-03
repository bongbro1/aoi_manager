namespace AOIManager.UI.Controls
{
    partial class uMachineControl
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tblMainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblMachineName = new System.Windows.Forms.Label();
            this.pnlPreview = new System.Windows.Forms.Panel();
            this.gbConfig = new System.Windows.Forms.GroupBox();
            this.btnFullscreen = new System.Windows.Forms.Button();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.lblIP = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassInput = new System.Windows.Forms.Label();
            this.lblIpInput = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.txtIP = new System.Windows.Forms.TextBox();
            this.lblPortInput = new System.Windows.Forms.Label();
            this.tblMainLayout.SuspendLayout();
            this.gbConfig.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblMainLayout
            // 
            this.tblMainLayout.ColumnCount = 1;
            this.tblMainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblMainLayout.Controls.Add(this.lblMachineName, 0, 0);
            this.tblMainLayout.Controls.Add(this.pnlPreview, 0, 1);
            this.tblMainLayout.Controls.Add(this.gbConfig, 0, 2);
            this.tblMainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblMainLayout.Location = new System.Drawing.Point(0, 0);
            this.tblMainLayout.Name = "tblMainLayout";
            this.tblMainLayout.RowCount = 3;
            this.tblMainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tblMainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblMainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 82F));
            this.tblMainLayout.Size = new System.Drawing.Size(508, 478);
            this.tblMainLayout.TabIndex = 0;
            // 
            // lblMachineName
            // 
            this.lblMachineName.AutoSize = true;
            this.lblMachineName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMachineName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMachineName.Location = new System.Drawing.Point(3, 0);
            this.lblMachineName.Name = "lblMachineName";
            this.lblMachineName.Size = new System.Drawing.Size(502, 25);
            this.lblMachineName.TabIndex = 0;
            this.lblMachineName.Text = "Công đoạn";
            this.lblMachineName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlPreview
            // 
            this.pnlPreview.BackColor = System.Drawing.Color.Black;
            this.pnlPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPreview.Location = new System.Drawing.Point(3, 28);
            this.pnlPreview.Name = "pnlPreview";
            this.pnlPreview.Size = new System.Drawing.Size(502, 365);
            this.pnlPreview.TabIndex = 1;
            // 
            // gbConfig
            // 
            this.gbConfig.Controls.Add(this.btnFullscreen);
            this.gbConfig.Controls.Add(this.btnDisconnect);
            this.gbConfig.Controls.Add(this.btnConnect);
            this.gbConfig.Controls.Add(this.lblIP);
            this.gbConfig.Controls.Add(this.lblStatus);
            this.gbConfig.Controls.Add(this.txtPassword);
            this.gbConfig.Controls.Add(this.lblPassInput);
            this.gbConfig.Controls.Add(this.lblIpInput);
            this.gbConfig.Controls.Add(this.txtPort);
            this.gbConfig.Controls.Add(this.txtIP);
            this.gbConfig.Controls.Add(this.lblPortInput);
            this.gbConfig.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbConfig.Location = new System.Drawing.Point(3, 399);
            this.gbConfig.Name = "gbConfig";
            this.gbConfig.Size = new System.Drawing.Size(502, 76);
            this.gbConfig.TabIndex = 2;
            this.gbConfig.TabStop = false;
            this.gbConfig.Text = "Thông tin";
            // 
            // btnFullscreen
            // 
            this.btnFullscreen.Location = new System.Drawing.Point(393, 13);
            this.btnFullscreen.Name = "btnFullscreen";
            this.btnFullscreen.Size = new System.Drawing.Size(81, 21);
            this.btnFullscreen.TabIndex = 0;
            this.btnFullscreen.Text = "Phóng to";
            this.btnFullscreen.UseVisualStyleBackColor = true;
            this.btnFullscreen.Click += new System.EventHandler(this.btnFullscreen_Click);
            // 
            // btnDisconnect
            // 
            this.btnDisconnect.Location = new System.Drawing.Point(394, 40);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(80, 25);
            this.btnDisconnect.TabIndex = 7;
            this.btnDisconnect.Text = "Disconnect";
            this.btnDisconnect.UseVisualStyleBackColor = true;
            this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(304, 40);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(80, 25);
            this.btnConnect.TabIndex = 6;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // lblIP
            // 
            this.lblIP.AutoSize = true;
            this.lblIP.Location = new System.Drawing.Point(10, 18);
            this.lblIP.Name = "lblIP";
            this.lblIP.Size = new System.Drawing.Size(107, 13);
            this.lblIP.TabIndex = 0;
            this.lblIP.Text = "IP : 192.168.101.115";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(10, 46);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(91, 13);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Status : 🔴 Offline";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(167, 45);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(120, 20);
            this.txtPassword.TabIndex = 5;
            this.txtPassword.Text = "1";
            // 
            // lblPassInput
            // 
            this.lblPassInput.AutoSize = true;
            this.lblPassInput.Location = new System.Drawing.Point(132, 48);
            this.lblPassInput.Name = "lblPassInput";
            this.lblPassInput.Size = new System.Drawing.Size(33, 13);
            this.lblPassInput.TabIndex = 4;
            this.lblPassInput.Text = "Pass:";
            // 
            // lblIpInput
            // 
            this.lblIpInput.AutoSize = true;
            this.lblIpInput.Location = new System.Drawing.Point(132, 16);
            this.lblIpInput.Name = "lblIpInput";
            this.lblIpInput.Size = new System.Drawing.Size(20, 13);
            this.lblIpInput.TabIndex = 0;
            this.lblIpInput.Text = "IP:";
            // 
            // txtPort
            // 
            this.txtPort.Location = new System.Drawing.Point(337, 13);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(50, 20);
            this.txtPort.TabIndex = 3;
            this.txtPort.Text = "5900";
            // 
            // txtIP
            // 
            this.txtIP.Location = new System.Drawing.Point(167, 13);
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(120, 20);
            this.txtIP.TabIndex = 1;
            this.txtIP.Text = "192.168.101.115";
            // 
            // lblPortInput
            // 
            this.lblPortInput.AutoSize = true;
            this.lblPortInput.Location = new System.Drawing.Point(302, 16);
            this.lblPortInput.Name = "lblPortInput";
            this.lblPortInput.Size = new System.Drawing.Size(29, 13);
            this.lblPortInput.TabIndex = 2;
            this.lblPortInput.Text = "Port:";
            // 
            // uMachineControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.tblMainLayout);
            this.Name = "uMachineControl";
            this.Size = new System.Drawing.Size(508, 478);
            this.tblMainLayout.ResumeLayout(false);
            this.tblMainLayout.PerformLayout();
            this.gbConfig.ResumeLayout(false);
            this.gbConfig.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblMainLayout;
        private System.Windows.Forms.Label lblMachineName;
        private System.Windows.Forms.Panel pnlPreview;
        private System.Windows.Forms.Button btnFullscreen;
        private System.Windows.Forms.GroupBox gbConfig;
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblIpInput;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.Label lblPortInput;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label lblPassInput;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisconnect;
        //private System.Windows.Forms.GroupBox gbConfig;
    }
}