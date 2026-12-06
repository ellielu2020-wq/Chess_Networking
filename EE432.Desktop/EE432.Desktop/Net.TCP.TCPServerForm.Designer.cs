namespace EE432.Net.TCP {
    partial class TCPServerForm {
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
            MainStatusStrip = new StatusStrip();
            OutputToolStripStatusLabel = new ToolStripStatusLabel();
            ConnectionGroupBox = new GroupBox();
            EndPointListBox = new ListBox();
            StartServerButton = new Button();
            DisconnectClientButton = new Button();
            StopServerButton = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            ServerIPAddressTextBox = new TextBox();
            ServerPortTextBox = new TextBox();
            CommunicationGroupBox = new GroupBox();
            SendAllButton = new Button();
            SendSelectedButton = new Button();
            label7 = new Label();
            LogTextBox = new TextBox();
            label5 = new Label();
            label6 = new Label();
            SentTextBox = new TextBox();
            ReceivedTextBox = new TextBox();
            MainStatusStrip.SuspendLayout();
            ConnectionGroupBox.SuspendLayout();
            CommunicationGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // MainStatusStrip
            // 
            MainStatusStrip.Items.AddRange(new ToolStripItem[] { OutputToolStripStatusLabel });
            MainStatusStrip.Location = new Point(0, 539);
            MainStatusStrip.Name = "MainStatusStrip";
            MainStatusStrip.Size = new Size(584, 22);
            MainStatusStrip.TabIndex = 18;
            MainStatusStrip.Text = "statusStrip1";
            // 
            // OutputToolStripStatusLabel
            // 
            OutputToolStripStatusLabel.Name = "OutputToolStripStatusLabel";
            OutputToolStripStatusLabel.Size = new Size(0, 17);
            // 
            // ConnectionGroupBox
            // 
            ConnectionGroupBox.Controls.Add(EndPointListBox);
            ConnectionGroupBox.Controls.Add(StartServerButton);
            ConnectionGroupBox.Controls.Add(DisconnectClientButton);
            ConnectionGroupBox.Controls.Add(StopServerButton);
            ConnectionGroupBox.Controls.Add(label4);
            ConnectionGroupBox.Controls.Add(label3);
            ConnectionGroupBox.Controls.Add(label2);
            ConnectionGroupBox.Controls.Add(ServerIPAddressTextBox);
            ConnectionGroupBox.Controls.Add(ServerPortTextBox);
            ConnectionGroupBox.Location = new Point(12, 3);
            ConnectionGroupBox.Name = "ConnectionGroupBox";
            ConnectionGroupBox.Size = new Size(560, 345);
            ConnectionGroupBox.TabIndex = 16;
            ConnectionGroupBox.TabStop = false;
            ConnectionGroupBox.Text = "Connection:";
            // 
            // EndPointListBox
            // 
            EndPointListBox.FormattingEnabled = true;
            EndPointListBox.ItemHeight = 15;
            EndPointListBox.Location = new Point(130, 80);
            EndPointListBox.Name = "EndPointListBox";
            EndPointListBox.SelectionMode = SelectionMode.MultiExtended;
            EndPointListBox.Size = new Size(224, 259);
            EndPointListBox.TabIndex = 8;
            EndPointListBox.SelectedIndexChanged += EndPointListBox_SelectedIndexChanged;
            // 
            // StartServerButton
            // 
            StartServerButton.Location = new Point(360, 23);
            StartServerButton.Name = "StartServerButton";
            StartServerButton.Size = new Size(194, 23);
            StartServerButton.TabIndex = 7;
            StartServerButton.Text = "Start";
            StartServerButton.UseVisualStyleBackColor = true;
            StartServerButton.Click += StartServerButton_Click;
            // 
            // DisconnectClientButton
            // 
            DisconnectClientButton.Location = new Point(360, 80);
            DisconnectClientButton.Name = "DisconnectClientButton";
            DisconnectClientButton.Size = new Size(194, 23);
            DisconnectClientButton.TabIndex = 6;
            DisconnectClientButton.Text = "Disconnect";
            DisconnectClientButton.UseVisualStyleBackColor = true;
            DisconnectClientButton.Click += DisconnectClientButton_Click;
            // 
            // StopServerButton
            // 
            StopServerButton.Location = new Point(360, 51);
            StopServerButton.Name = "StopServerButton";
            StopServerButton.Size = new Size(194, 23);
            StopServerButton.TabIndex = 5;
            StopServerButton.Text = "Stop";
            StopServerButton.UseVisualStyleBackColor = true;
            StopServerButton.Click += StopServerButton_Click;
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
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 83);
            label2.Name = "label2";
            label2.Size = new Size(92, 15);
            label2.TabIndex = 0;
            label2.Text = "Client Endpoint:";
            // 
            // ServerIPAddressTextBox
            // 
            ServerIPAddressTextBox.Location = new Point(130, 23);
            ServerIPAddressTextBox.Name = "ServerIPAddressTextBox";
            ServerIPAddressTextBox.Size = new Size(224, 23);
            ServerIPAddressTextBox.TabIndex = 1;
            // 
            // ServerPortTextBox
            // 
            ServerPortTextBox.Location = new Point(130, 51);
            ServerPortTextBox.Name = "ServerPortTextBox";
            ServerPortTextBox.Size = new Size(224, 23);
            ServerPortTextBox.TabIndex = 2;
            // 
            // CommunicationGroupBox
            // 
            CommunicationGroupBox.Controls.Add(SendAllButton);
            CommunicationGroupBox.Controls.Add(SendSelectedButton);
            CommunicationGroupBox.Controls.Add(label7);
            CommunicationGroupBox.Controls.Add(LogTextBox);
            CommunicationGroupBox.Controls.Add(label5);
            CommunicationGroupBox.Controls.Add(label6);
            CommunicationGroupBox.Controls.Add(SentTextBox);
            CommunicationGroupBox.Controls.Add(ReceivedTextBox);
            CommunicationGroupBox.Location = new Point(12, 354);
            CommunicationGroupBox.Name = "CommunicationGroupBox";
            CommunicationGroupBox.Size = new Size(560, 173);
            CommunicationGroupBox.TabIndex = 17;
            CommunicationGroupBox.TabStop = false;
            CommunicationGroupBox.Text = "Communication";
            // 
            // SendAllButton
            // 
            SendAllButton.Location = new Point(360, 22);
            SendAllButton.Name = "SendAllButton";
            SendAllButton.Size = new Size(194, 23);
            SendAllButton.TabIndex = 12;
            SendAllButton.Text = "Send All";
            SendAllButton.UseVisualStyleBackColor = true;
            SendAllButton.Click += SendAllButton_Click;
            // 
            // SendSelectedButton
            // 
            SendSelectedButton.Location = new Point(360, 51);
            SendSelectedButton.Name = "SendSelectedButton";
            SendSelectedButton.Size = new Size(194, 23);
            SendSelectedButton.TabIndex = 11;
            SendSelectedButton.Text = "Send Selected";
            SendSelectedButton.UseVisualStyleBackColor = true;
            SendSelectedButton.Click += SendSelectedButton_Click;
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
            // LogTextBox
            // 
            LogTextBox.Enabled = false;
            LogTextBox.Location = new Point(130, 80);
            LogTextBox.Multiline = true;
            LogTextBox.Name = "LogTextBox";
            LogTextBox.Size = new Size(224, 87);
            LogTextBox.TabIndex = 9;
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
            // 
            // ReceivedTextBox
            // 
            ReceivedTextBox.Enabled = false;
            ReceivedTextBox.Location = new Point(130, 51);
            ReceivedTextBox.Name = "ReceivedTextBox";
            ReceivedTextBox.Size = new Size(224, 23);
            ReceivedTextBox.TabIndex = 8;
            // 
            // TCPServerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 561);
            Controls.Add(MainStatusStrip);
            Controls.Add(ConnectionGroupBox);
            Controls.Add(CommunicationGroupBox);
            MaximumSize = new Size(600, 600);
            MinimumSize = new Size(600, 600);
            Name = "TCPServerForm";
            Text = "Net";
            Load += TCPServerForm_Load;
            MainStatusStrip.ResumeLayout(false);
            MainStatusStrip.PerformLayout();
            ConnectionGroupBox.ResumeLayout(false);
            ConnectionGroupBox.PerformLayout();
            CommunicationGroupBox.ResumeLayout(false);
            CommunicationGroupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip MainStatusStrip;
        private ToolStripStatusLabel OutputToolStripStatusLabel;
        private GroupBox ConnectionGroupBox;
        private Button StartServerButton;
        private Button DisconnectClientButton;
        private Button StopServerButton;
        private Label label4;
        private Label label3;
        private Label label1;
        private Label label2;
        private TextBox ServerIPAddressTextBox;
        private TextBox ServerPortTextBox;
        private GroupBox CommunicationGroupBox;
        private Label label7;
        private TextBox LogTextBox;
        private Button SendButton;
        private Label label5;
        private Label label6;
        private TextBox SentTextBox;
        private TextBox ReceivedTextBox;
        private ListBox EndPointListBox;
        private Button SendSelectedButton;
        private Button SendAllButton;
    }
}