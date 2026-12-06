namespace EE432.Net.TCP {
    partial class TCPClientForm {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            OutputToolStripStatusLabel = new ToolStripStatusLabel();
            ReceivedTextBox = new TextBox();
            CloseButton = new Button();
            ConnectClientButton = new Button();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            label2 = new Label();
            ServerIPAddressTextBox = new TextBox();
            ClientPortTextBox = new TextBox();
            SendButton = new Button();
            label5 = new Label();
            label6 = new Label();
            SentTextBox = new TextBox();
            ServerPortTextBox = new TextBox();
            label7 = new Label();
            ClientIPAddressComboBox = new ComboBox();
            statusStrip1 = new StatusStrip();
            ConnectionGroupBox = new GroupBox();
            PingServerButton = new Button();
            LogTextBox = new TextBox();
            CommunicationGroupBox = new GroupBox();
            statusStrip1.SuspendLayout();
            ConnectionGroupBox.SuspendLayout();
            CommunicationGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // OutputToolStripStatusLabel
            // 
            OutputToolStripStatusLabel.Name = "OutputToolStripStatusLabel";
            OutputToolStripStatusLabel.Size = new Size(0, 17);
            // 
            // ReceivedTextBox
            // 
            ReceivedTextBox.Enabled = false;
            ReceivedTextBox.Location = new Point(130, 51);
            ReceivedTextBox.Name = "ReceivedTextBox";
            ReceivedTextBox.Size = new Size(224, 23);
            ReceivedTextBox.TabIndex = 8;
            // 
            // CloseButton
            // 
            CloseButton.Location = new Point(360, 80);
            CloseButton.Name = "CloseButton";
            CloseButton.Size = new Size(194, 23);
            CloseButton.TabIndex = 6;
            CloseButton.Text = "Close";
            CloseButton.UseVisualStyleBackColor = true;
            CloseButton.Click += CloseButton_Click;
            // 
            // ConnectClientButton
            // 
            ConnectClientButton.Location = new Point(360, 51);
            ConnectClientButton.Name = "ConnectClientButton";
            ConnectClientButton.Size = new Size(194, 23);
            ConnectClientButton.TabIndex = 5;
            ConnectClientButton.Text = "Connect";
            ConnectClientButton.UseVisualStyleBackColor = true;
            ConnectClientButton.Click += ConnectButton_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 56);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 0;
            label4.Text = "Server Port:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 26);
            label3.Name = "label3";
            label3.Size = new Size(96, 15);
            label3.TabIndex = 0;
            label3.Text = "Server IPAddress:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 112);
            label1.Name = "label1";
            label1.Size = new Size(59, 15);
            label1.TabIndex = 0;
            label1.Text = "Cliet Port:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 83);
            label2.Name = "label2";
            label2.Size = new Size(95, 15);
            label2.TabIndex = 0;
            label2.Text = "Client IPAddress:";
            // 
            // ServerIPAddressTextBox
            // 
            ServerIPAddressTextBox.Location = new Point(130, 23);
            ServerIPAddressTextBox.Name = "ServerIPAddressTextBox";
            ServerIPAddressTextBox.Size = new Size(224, 23);
            ServerIPAddressTextBox.TabIndex = 1;
            // 
            // ClientPortTextBox
            // 
            ClientPortTextBox.Location = new Point(130, 109);
            ClientPortTextBox.Name = "ClientPortTextBox";
            ClientPortTextBox.Size = new Size(224, 23);
            ClientPortTextBox.TabIndex = 4;
            // 
            // SendButton
            // 
            SendButton.Location = new Point(360, 22);
            SendButton.Name = "SendButton";
            SendButton.Size = new Size(194, 23);
            SendButton.TabIndex = 10;
            SendButton.Text = "Send";
            SendButton.UseVisualStyleBackColor = true;
            SendButton.Click += SendButton_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 54);
            label5.Name = "label5";
            label5.Size = new Size(57, 15);
            label5.TabIndex = 0;
            label5.Text = "Received:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 25);
            label6.Name = "label6";
            label6.Size = new Size(33, 15);
            label6.TabIndex = 0;
            label6.Text = "Sent:";
            // 
            // SentTextBox
            // 
            SentTextBox.Location = new Point(130, 22);
            SentTextBox.Name = "SentTextBox";
            SentTextBox.Size = new Size(224, 23);
            SentTextBox.TabIndex = 7;
            SentTextBox.KeyDown += SentTextBox_KeyDown;
            // 
            // ServerPortTextBox
            // 
            ServerPortTextBox.Location = new Point(130, 51);
            ServerPortTextBox.Name = "ServerPortTextBox";
            ServerPortTextBox.Size = new Size(224, 23);
            ServerPortTextBox.TabIndex = 2;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 83);
            label7.Name = "label7";
            label7.Size = new Size(30, 15);
            label7.TabIndex = 0;
            label7.Text = "Log:";
            // 
            // ClientIPAddressComboBox
            // 
            ClientIPAddressComboBox.FormattingEnabled = true;
            ClientIPAddressComboBox.Location = new Point(130, 80);
            ClientIPAddressComboBox.Name = "ClientIPAddressComboBox";
            ClientIPAddressComboBox.Size = new Size(224, 23);
            ClientIPAddressComboBox.TabIndex = 3;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { OutputToolStripStatusLabel });
            statusStrip1.Location = new Point(0, 339);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(584, 22);
            statusStrip1.TabIndex = 15;
            statusStrip1.Text = "statusStrip1";
            // 
            // ConnectionGroupBox
            // 
            ConnectionGroupBox.Controls.Add(PingServerButton);
            ConnectionGroupBox.Controls.Add(CloseButton);
            ConnectionGroupBox.Controls.Add(ConnectClientButton);
            ConnectionGroupBox.Controls.Add(label4);
            ConnectionGroupBox.Controls.Add(label3);
            ConnectionGroupBox.Controls.Add(label1);
            ConnectionGroupBox.Controls.Add(label2);
            ConnectionGroupBox.Controls.Add(ServerIPAddressTextBox);
            ConnectionGroupBox.Controls.Add(ClientPortTextBox);
            ConnectionGroupBox.Controls.Add(ServerPortTextBox);
            ConnectionGroupBox.Controls.Add(ClientIPAddressComboBox);
            ConnectionGroupBox.Location = new Point(12, 6);
            ConnectionGroupBox.Name = "ConnectionGroupBox";
            ConnectionGroupBox.Size = new Size(560, 145);
            ConnectionGroupBox.TabIndex = 13;
            ConnectionGroupBox.TabStop = false;
            ConnectionGroupBox.Text = "Connection:";
            // 
            // PingServerButton
            // 
            PingServerButton.Location = new Point(360, 23);
            PingServerButton.Name = "PingServerButton";
            PingServerButton.Size = new Size(194, 23);
            PingServerButton.TabIndex = 7;
            PingServerButton.Text = "Ping";
            PingServerButton.UseVisualStyleBackColor = true;
            PingServerButton.Click += PingServerButton_Click;
            // 
            // LogTextBox
            // 
            LogTextBox.Enabled = false;
            LogTextBox.Location = new Point(130, 80);
            LogTextBox.Multiline = true;
            LogTextBox.Name = "LogTextBox";
            LogTextBox.Size = new Size(224, 87);
            LogTextBox.TabIndex = 9;
            // 
            // CommunicationGroupBox
            // 
            CommunicationGroupBox.Controls.Add(label7);
            CommunicationGroupBox.Controls.Add(LogTextBox);
            CommunicationGroupBox.Controls.Add(SendButton);
            CommunicationGroupBox.Controls.Add(label5);
            CommunicationGroupBox.Controls.Add(label6);
            CommunicationGroupBox.Controls.Add(SentTextBox);
            CommunicationGroupBox.Controls.Add(ReceivedTextBox);
            CommunicationGroupBox.Location = new Point(12, 157);
            CommunicationGroupBox.Name = "CommunicationGroupBox";
            CommunicationGroupBox.Size = new Size(560, 173);
            CommunicationGroupBox.TabIndex = 14;
            CommunicationGroupBox.TabStop = false;
            CommunicationGroupBox.Text = "Communication";
            // 
            // TCPClientForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 361);
            Controls.Add(statusStrip1);
            Controls.Add(ConnectionGroupBox);
            Controls.Add(CommunicationGroupBox);
            MaximumSize = new Size(600, 400);
            MinimumSize = new Size(600, 400);
            Name = "TCPClientForm";
            Text = "Net";
            FormClosing += TCPClientForm_FormClosing;
            Load += TCPClientForm_Load;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ConnectionGroupBox.ResumeLayout(false);
            ConnectionGroupBox.PerformLayout();
            CommunicationGroupBox.ResumeLayout(false);
            CommunicationGroupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStripStatusLabel OutputToolStripStatusLabel;
        private TextBox ReceivedTextBox;
        private Button CloseButton;
        private Button ConnectClientButton;
        private Label label4;
        private Label label3;
        private Label label1;
        private Label label2;
        private TextBox ServerIPAddressTextBox;
        private TextBox ClientPortTextBox;
        private Button SendButton;
        private Label label5;
        private Label label6;
        private TextBox SentTextBox;
        private TextBox ServerPortTextBox;
        private Label label7;
        private ComboBox ClientIPAddressComboBox;
        private StatusStrip statusStrip1;
        private GroupBox ConnectionGroupBox;
        private TextBox LogTextBox;
        private GroupBox CommunicationGroupBox;
        private Button PingServerButton;
    }
}