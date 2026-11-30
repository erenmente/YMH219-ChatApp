namespace ChatApp.Client.Forms;

partial class ClientForm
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
        this.grpConnection = new System.Windows.Forms.GroupBox();
        this.lblServer = new System.Windows.Forms.Label();
        this.txtServer = new System.Windows.Forms.TextBox();
        this.lblPort = new System.Windows.Forms.Label();
        this.nudPort = new System.Windows.Forms.NumericUpDown();
        this.lblUsername = new System.Windows.Forms.Label();
        this.txtUsername = new System.Windows.Forms.TextBox();
        this.btnConnect = new System.Windows.Forms.Button();
        this.btnDisconnect = new System.Windows.Forms.Button();
        this.lblStatus = new System.Windows.Forms.Label();
        this.rtbMessages = new System.Windows.Forms.RichTextBox();
        this.lblUsers = new System.Windows.Forms.Label();
        this.lstUsers = new System.Windows.Forms.ListBox();
        this.lblRecipient = new System.Windows.Forms.Label();
        this.txtMessage = new System.Windows.Forms.TextBox();
        this.btnSend = new System.Windows.Forms.Button();
        this.btnSaveHistory = new System.Windows.Forms.Button();
        this.grpConnection.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudPort)).BeginInit();
        this.SuspendLayout();
        //
        // grpConnection
        //
        this.grpConnection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.grpConnection.Controls.Add(this.lblServer);
        this.grpConnection.Controls.Add(this.txtServer);
        this.grpConnection.Controls.Add(this.lblPort);
        this.grpConnection.Controls.Add(this.nudPort);
        this.grpConnection.Controls.Add(this.lblUsername);
        this.grpConnection.Controls.Add(this.txtUsername);
        this.grpConnection.Controls.Add(this.btnConnect);
        this.grpConnection.Controls.Add(this.btnDisconnect);
        this.grpConnection.Location = new System.Drawing.Point(12, 8);
        this.grpConnection.Name = "grpConnection";
        this.grpConnection.Size = new System.Drawing.Size(756, 62);
        this.grpConnection.TabIndex = 0;
        this.grpConnection.TabStop = false;
        this.grpConnection.Text = "Bağlantı";
        //
        // lblServer
        //
        this.lblServer.AutoSize = true;
        this.lblServer.Location = new System.Drawing.Point(12, 27);
        this.lblServer.Name = "lblServer";
        this.lblServer.Size = new System.Drawing.Size(48, 15);
        this.lblServer.TabIndex = 0;
        this.lblServer.Text = "Sunucu:";
        //
        // txtServer
        //
        this.txtServer.Location = new System.Drawing.Point(66, 24);
        this.txtServer.Name = "txtServer";
        this.txtServer.Size = new System.Drawing.Size(120, 23);
        this.txtServer.TabIndex = 1;
        this.txtServer.Text = "127.0.0.1";
        //
        // lblPort
        //
        this.lblPort.AutoSize = true;
        this.lblPort.Location = new System.Drawing.Point(196, 27);
        this.lblPort.Name = "lblPort";
        this.lblPort.Size = new System.Drawing.Size(32, 15);
        this.lblPort.TabIndex = 2;
        this.lblPort.Text = "Port:";
        //
        // nudPort
        //
        this.nudPort.Location = new System.Drawing.Point(232, 24);
        this.nudPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        this.nudPort.Minimum = new decimal(new int[] { 1024, 0, 0, 0 });
        this.nudPort.Name = "nudPort";
        this.nudPort.Size = new System.Drawing.Size(70, 23);
        this.nudPort.TabIndex = 3;
        this.nudPort.Value = new decimal(new int[] { 5000, 0, 0, 0 });
        //
        // lblUsername
        //
        this.lblUsername.AutoSize = true;
        this.lblUsername.Location = new System.Drawing.Point(314, 27);
        this.lblUsername.Name = "lblUsername";
        this.lblUsername.Size = new System.Drawing.Size(79, 15);
        this.lblUsername.TabIndex = 4;
        this.lblUsername.Text = "Kullanıcı adı:";
        //
        // txtUsername
        //
        this.txtUsername.Location = new System.Drawing.Point(398, 24);
        this.txtUsername.MaxLength = 20;
        this.txtUsername.Name = "txtUsername";
        this.txtUsername.Size = new System.Drawing.Size(130, 23);
        this.txtUsername.TabIndex = 5;
        //
        // btnConnect
        //
        this.btnConnect.Location = new System.Drawing.Point(540, 21);
        this.btnConnect.Name = "btnConnect";
        this.btnConnect.Size = new System.Drawing.Size(90, 29);
        this.btnConnect.TabIndex = 6;
        this.btnConnect.Text = "Bağlan";
        this.btnConnect.UseVisualStyleBackColor = true;
        this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
        //
        // btnDisconnect
        //
        this.btnDisconnect.Location = new System.Drawing.Point(636, 21);
        this.btnDisconnect.Name = "btnDisconnect";
        this.btnDisconnect.Size = new System.Drawing.Size(110, 29);
        this.btnDisconnect.TabIndex = 7;
        this.btnDisconnect.Text = "Bağlantıyı Kes";
        this.btnDisconnect.UseVisualStyleBackColor = true;
        this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
        //
        // lblStatus
        //
        this.lblStatus.AutoSize = true;
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblStatus.ForeColor = System.Drawing.Color.Gray;
        this.lblStatus.Location = new System.Drawing.Point(12, 78);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(95, 17);
        this.lblStatus.TabIndex = 1;
        this.lblStatus.Text = "● Bağlı değil";
        //
        // rtbMessages
        //
        this.rtbMessages.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
        | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.rtbMessages.BackColor = System.Drawing.Color.White;
        this.rtbMessages.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.rtbMessages.Location = new System.Drawing.Point(12, 100);
        this.rtbMessages.Name = "rtbMessages";
        this.rtbMessages.ReadOnly = true;
        this.rtbMessages.Size = new System.Drawing.Size(560, 360);
        this.rtbMessages.TabIndex = 2;
        this.rtbMessages.Text = "";
        //
        // lblUsers
        //
        this.lblUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.lblUsers.AutoSize = true;
        this.lblUsers.Location = new System.Drawing.Point(584, 80);
        this.lblUsers.Name = "lblUsers";
        this.lblUsers.Size = new System.Drawing.Size(135, 15);
        this.lblUsers.TabIndex = 3;
        this.lblUsers.Text = "Çevrimiçi kullanıcılar:";
        //
        // lstUsers
        //
        this.lstUsers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.lstUsers.FormattingEnabled = true;
        this.lstUsers.IntegralHeight = false;
        this.lstUsers.ItemHeight = 15;
        this.lstUsers.Location = new System.Drawing.Point(584, 100);
        this.lstUsers.Name = "lstUsers";
        this.lstUsers.Size = new System.Drawing.Size(184, 330);
        this.lstUsers.TabIndex = 4;
        this.lstUsers.SelectedIndexChanged += new System.EventHandler(this.lstUsers_SelectedIndexChanged);
        //
        // lblRecipient
        //
        this.lblRecipient.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.lblRecipient.AutoSize = true;
        this.lblRecipient.ForeColor = System.Drawing.SystemColors.GrayText;
        this.lblRecipient.Location = new System.Drawing.Point(12, 468);
        this.lblRecipient.Name = "lblRecipient";
        this.lblRecipient.Size = new System.Drawing.Size(300, 15);
        this.lblRecipient.TabIndex = 5;
        this.lblRecipient.Text = "Alıcı: Herkes (özel mesaj için sağdan kullanıcı seçin)";
        //
        // txtMessage
        //
        this.txtMessage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.txtMessage.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtMessage.Location = new System.Drawing.Point(12, 488);
        this.txtMessage.MaxLength = 1000;
        this.txtMessage.Name = "txtMessage";
        this.txtMessage.PlaceholderText = "Mesajınızı yazın ve Enter'a basın...";
        this.txtMessage.Size = new System.Drawing.Size(470, 25);
        this.txtMessage.TabIndex = 6;
        //
        // btnSend
        //
        this.btnSend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this.btnSend.Location = new System.Drawing.Point(490, 486);
        this.btnSend.Name = "btnSend";
        this.btnSend.Size = new System.Drawing.Size(82, 29);
        this.btnSend.TabIndex = 7;
        this.btnSend.Text = "Gönder";
        this.btnSend.UseVisualStyleBackColor = true;
        this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
        //
        // btnSaveHistory
        //
        this.btnSaveHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this.btnSaveHistory.Location = new System.Drawing.Point(584, 440);
        this.btnSaveHistory.Name = "btnSaveHistory";
        this.btnSaveHistory.Size = new System.Drawing.Size(184, 30);
        this.btnSaveHistory.TabIndex = 8;
        this.btnSaveHistory.Text = "Geçmişi Kaydet (.txt)";
        this.btnSaveHistory.UseVisualStyleBackColor = true;
        this.btnSaveHistory.Click += new System.EventHandler(this.btnSaveHistory_Click);
        //
        // ClientForm
        //
        this.AcceptButton = this.btnSend;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(780, 530);
        this.Controls.Add(this.grpConnection);
        this.Controls.Add(this.lblStatus);
        this.Controls.Add(this.rtbMessages);
        this.Controls.Add(this.lblUsers);
        this.Controls.Add(this.lstUsers);
        this.Controls.Add(this.lblRecipient);
        this.Controls.Add(this.txtMessage);
        this.Controls.Add(this.btnSend);
        this.Controls.Add(this.btnSaveHistory);
        this.MinimumSize = new System.Drawing.Size(700, 420);
        this.Name = "ClientForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Chat İstemcisi - YMH219";
        this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ClientForm_FormClosing);
        this.grpConnection.ResumeLayout(false);
        this.grpConnection.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudPort)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.GroupBox grpConnection;
    private System.Windows.Forms.Label lblServer;
    private System.Windows.Forms.TextBox txtServer;
    private System.Windows.Forms.Label lblPort;
    private System.Windows.Forms.NumericUpDown nudPort;
    private System.Windows.Forms.Label lblUsername;
    private System.Windows.Forms.TextBox txtUsername;
    private System.Windows.Forms.Button btnConnect;
    private System.Windows.Forms.Button btnDisconnect;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.RichTextBox rtbMessages;
    private System.Windows.Forms.Label lblUsers;
    private System.Windows.Forms.ListBox lstUsers;
    private System.Windows.Forms.Label lblRecipient;
    private System.Windows.Forms.TextBox txtMessage;
    private System.Windows.Forms.Button btnSend;
    private System.Windows.Forms.Button btnSaveHistory;
}
