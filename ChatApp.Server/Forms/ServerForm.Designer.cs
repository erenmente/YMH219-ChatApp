namespace ChatApp.Server.Forms;

partial class ServerForm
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
        this.grpServer = new System.Windows.Forms.GroupBox();
        this.lblPort = new System.Windows.Forms.Label();
        this.nudPort = new System.Windows.Forms.NumericUpDown();
        this.btnStart = new System.Windows.Forms.Button();
        this.btnStop = new System.Windows.Forms.Button();
        this.lblStatus = new System.Windows.Forms.Label();
        this.lblLocalIp = new System.Windows.Forms.Label();
        this.lblClients = new System.Windows.Forms.Label();
        this.lvClients = new System.Windows.Forms.ListView();
        this.colUsername = new System.Windows.Forms.ColumnHeader();
        this.colEndPoint = new System.Windows.Forms.ColumnHeader();
        this.colConnectedAt = new System.Windows.Forms.ColumnHeader();
        this.lblLog = new System.Windows.Forms.Label();
        this.rtbLog = new System.Windows.Forms.RichTextBox();
        this.txtAnnouncement = new System.Windows.Forms.TextBox();
        this.btnAnnounce = new System.Windows.Forms.Button();
        this.grpServer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudPort)).BeginInit();
        this.SuspendLayout();
        //
        // grpServer
        //
        this.grpServer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.grpServer.Controls.Add(this.lblPort);
        this.grpServer.Controls.Add(this.nudPort);
        this.grpServer.Controls.Add(this.btnStart);
        this.grpServer.Controls.Add(this.btnStop);
        this.grpServer.Controls.Add(this.lblStatus);
        this.grpServer.Controls.Add(this.lblLocalIp);
        this.grpServer.Location = new System.Drawing.Point(12, 8);
        this.grpServer.Name = "grpServer";
        this.grpServer.Size = new System.Drawing.Size(756, 62);
        this.grpServer.TabIndex = 0;
        this.grpServer.TabStop = false;
        this.grpServer.Text = "Sunucu";
        //
        // lblPort
        //
        this.lblPort.AutoSize = true;
        this.lblPort.Location = new System.Drawing.Point(12, 27);
        this.lblPort.Name = "lblPort";
        this.lblPort.Size = new System.Drawing.Size(32, 15);
        this.lblPort.TabIndex = 0;
        this.lblPort.Text = "Port:";
        //
        // nudPort
        //
        this.nudPort.Location = new System.Drawing.Point(50, 24);
        this.nudPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        this.nudPort.Minimum = new decimal(new int[] { 1024, 0, 0, 0 });
        this.nudPort.Name = "nudPort";
        this.nudPort.Size = new System.Drawing.Size(80, 23);
        this.nudPort.TabIndex = 1;
        this.nudPort.Value = new decimal(new int[] { 5000, 0, 0, 0 });
        //
        // btnStart
        //
        this.btnStart.Location = new System.Drawing.Point(145, 21);
        this.btnStart.Name = "btnStart";
        this.btnStart.Size = new System.Drawing.Size(130, 29);
        this.btnStart.TabIndex = 2;
        this.btnStart.Text = "Sunucuyu Başlat";
        this.btnStart.UseVisualStyleBackColor = true;
        this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
        //
        // btnStop
        //
        this.btnStop.Enabled = false;
        this.btnStop.Location = new System.Drawing.Point(281, 21);
        this.btnStop.Name = "btnStop";
        this.btnStop.Size = new System.Drawing.Size(110, 29);
        this.btnStop.TabIndex = 3;
        this.btnStop.Text = "Durdur";
        this.btnStop.UseVisualStyleBackColor = true;
        this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
        //
        // lblStatus
        //
        this.lblStatus.AutoSize = true;
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblStatus.ForeColor = System.Drawing.Color.Gray;
        this.lblStatus.Location = new System.Drawing.Point(405, 27);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(110, 17);
        this.lblStatus.TabIndex = 4;
        this.lblStatus.Text = "● Sunucu kapalı";
        //
        // lblLocalIp
        //
        this.lblLocalIp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.lblLocalIp.ForeColor = System.Drawing.SystemColors.GrayText;
        this.lblLocalIp.Location = new System.Drawing.Point(560, 27);
        this.lblLocalIp.Name = "lblLocalIp";
        this.lblLocalIp.Size = new System.Drawing.Size(186, 17);
        this.lblLocalIp.TabIndex = 5;
        this.lblLocalIp.Text = "Yerel IP: -";
        this.lblLocalIp.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblClients
        //
        this.lblClients.AutoSize = true;
        this.lblClients.Location = new System.Drawing.Point(12, 80);
        this.lblClients.Name = "lblClients";
        this.lblClients.Size = new System.Drawing.Size(110, 15);
        this.lblClients.TabIndex = 1;
        this.lblClients.Text = "Bağlı istemciler: 0";
        //
        // lvClients
        //
        this.lvClients.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
        | System.Windows.Forms.AnchorStyles.Left)));
        this.lvClients.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
        this.colUsername,
        this.colEndPoint,
        this.colConnectedAt});
        this.lvClients.FullRowSelect = true;
        this.lvClients.GridLines = true;
        this.lvClients.Location = new System.Drawing.Point(12, 100);
        this.lvClients.MultiSelect = false;
        this.lvClients.Name = "lvClients";
        this.lvClients.Size = new System.Drawing.Size(330, 360);
        this.lvClients.TabIndex = 2;
        this.lvClients.UseCompatibleStateImageBehavior = false;
        this.lvClients.View = System.Windows.Forms.View.Details;
        //
        // colUsername
        //
        this.colUsername.Text = "Kullanıcı Adı";
        this.colUsername.Width = 105;
        //
        // colEndPoint
        //
        this.colEndPoint.Text = "Adres (IP:Port)";
        this.colEndPoint.Width = 135;
        //
        // colConnectedAt
        //
        this.colConnectedAt.Text = "Bağlanma";
        this.colConnectedAt.Width = 75;
        //
        // lblLog
        //
        this.lblLog.AutoSize = true;
        this.lblLog.Location = new System.Drawing.Point(354, 80);
        this.lblLog.Name = "lblLog";
        this.lblLog.Size = new System.Drawing.Size(100, 15);
        this.lblLog.TabIndex = 3;
        this.lblLog.Text = "Sunucu kayıtları:";
        //
        // rtbLog
        //
        this.rtbLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
        | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.rtbLog.BackColor = System.Drawing.Color.White;
        this.rtbLog.Font = new System.Drawing.Font("Consolas", 9.75F);
        this.rtbLog.Location = new System.Drawing.Point(354, 100);
        this.rtbLog.Name = "rtbLog";
        this.rtbLog.ReadOnly = true;
        this.rtbLog.Size = new System.Drawing.Size(414, 360);
        this.rtbLog.TabIndex = 4;
        this.rtbLog.Text = "";
        //
        // txtAnnouncement
        //
        this.txtAnnouncement.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.txtAnnouncement.Location = new System.Drawing.Point(12, 476);
        this.txtAnnouncement.Name = "txtAnnouncement";
        this.txtAnnouncement.PlaceholderText = "Tüm kullanıcılara duyuru yazın...";
        this.txtAnnouncement.Size = new System.Drawing.Size(640, 23);
        this.txtAnnouncement.TabIndex = 5;
        //
        // btnAnnounce
        //
        this.btnAnnounce.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this.btnAnnounce.Enabled = false;
        this.btnAnnounce.Location = new System.Drawing.Point(660, 472);
        this.btnAnnounce.Name = "btnAnnounce";
        this.btnAnnounce.Size = new System.Drawing.Size(108, 30);
        this.btnAnnounce.TabIndex = 6;
        this.btnAnnounce.Text = "Duyuru Gönder";
        this.btnAnnounce.UseVisualStyleBackColor = true;
        this.btnAnnounce.Click += new System.EventHandler(this.btnAnnounce_Click);
        //
        // ServerForm
        //
        this.AcceptButton = this.btnAnnounce;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(780, 515);
        this.Controls.Add(this.grpServer);
        this.Controls.Add(this.lblClients);
        this.Controls.Add(this.lvClients);
        this.Controls.Add(this.lblLog);
        this.Controls.Add(this.rtbLog);
        this.Controls.Add(this.txtAnnouncement);
        this.Controls.Add(this.btnAnnounce);
        this.MinimumSize = new System.Drawing.Size(700, 420);
        this.Name = "ServerForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Chat Sunucusu - YMH219";
        this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ServerForm_FormClosing);
        this.Load += new System.EventHandler(this.ServerForm_Load);
        this.grpServer.ResumeLayout(false);
        this.grpServer.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudPort)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.GroupBox grpServer;
    private System.Windows.Forms.Label lblPort;
    private System.Windows.Forms.NumericUpDown nudPort;
    private System.Windows.Forms.Button btnStart;
    private System.Windows.Forms.Button btnStop;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.Label lblLocalIp;
    private System.Windows.Forms.Label lblClients;
    private System.Windows.Forms.ListView lvClients;
    private System.Windows.Forms.ColumnHeader colUsername;
    private System.Windows.Forms.ColumnHeader colEndPoint;
    private System.Windows.Forms.ColumnHeader colConnectedAt;
    private System.Windows.Forms.Label lblLog;
    private System.Windows.Forms.RichTextBox rtbLog;
    private System.Windows.Forms.TextBox txtAnnouncement;
    private System.Windows.Forms.Button btnAnnounce;
}
