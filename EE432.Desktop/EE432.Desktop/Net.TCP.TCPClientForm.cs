using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EE432.Net.TCP {
    public partial class TCPClientForm : Form {

        private EE432.Net.TCP.TCPClient TCPClient;
        private System.Threading.CancellationTokenSource cancellationTokenSource;
        private System.Threading.CancellationToken cancellationToken;
        public TCPClientForm() {
            InitializeComponent();

            // this.cancellationTokenSource = new CancellationTokenSource();
            // this.cancellationToken = cancellationTokenSource.Token;

            System.Net.IPHostEntry IPHostEntry;

            this.ServerIPAddressTextBox.Text = "127.0.0.1";
            this.ServerPortTextBox.Text = "10000";
            // this.ClientPortTextBox.Text = "8122";


            try {
                this.ClientIPAddressComboBox.Items.Clear();
                this.ClientIPAddressComboBox.Items.Add("127.0.0.1");
                IPHostEntry = System.Net.Dns.GetHostEntry(System.Environment.MachineName);
                foreach (System.Net.IPAddress IPAddress in IPHostEntry.AddressList) {
                    this.ClientIPAddressComboBox.Items.Add(IPAddress.ToString());
                }
                this.ConnectClientButton.Enabled = true;
                this.SendButton.Enabled = false;
                this.ServerIPAddressTextBox.Enabled = true;
                this.ServerPortTextBox.Enabled = true;
                this.ClientIPAddressComboBox.Enabled = true;
                this.ClientPortTextBox.Enabled = true;
            } catch (Exception ex) {
                System.Console.WriteLine("Warning: Failed to enumerate IPHostEntry.AddressList!");
                System.Console.WriteLine(ex.ToString());
            }

            this.OutputToolStripStatusLabel.Text = "Note: Settings loaded...";
        }

        private void TCPClientForm_Load(object sender, EventArgs e) {
            this.CloseButton.Enabled = false;
            this.SendButton.Enabled = false;

            this.SentTextBox.Enabled = false;
            this.ReceivedTextBox.Enabled = false;
        }

        private void ConnectButton_Click(object sender, EventArgs e) {
            // System.Net.IPAddress IPAddress = this.IP
            System.Net.IPAddress ServerIPAddress;
            System.Int32 ServerPort = 0;
            System.Net.IPAddress ClientIPAddress;
            System.Int32 ClientPort = 0;
            System.Net.IPEndPoint IPEndPoint;

            if (this.ServerIPAddressTextBox.Text.Length == 0) {
                this.OutputToolStripStatusLabel.Text = "Error: No Server IPAddress!";
            } else if (this.ServerPortTextBox.Text.Length == 0) {
                this.OutputToolStripStatusLabel.Text = "Error: No Server Port!";
            } else if (System.Net.IPAddress.TryParse(this.ServerIPAddressTextBox.Text, out ServerIPAddress) == false) {
                this.OutputToolStripStatusLabel.Text = "Error: No valid Server IPAddress!";
            } else if ((System.Int32.TryParse(this.ServerPortTextBox.Text, out ServerPort) == false) || (ServerPort < 0)) {
                this.OutputToolStripStatusLabel.Text = "Error: No valid Server Port!";
            } else {
                // Note: non critical, but allows control over local endpoint
                if ((this.ClientIPAddressComboBox.Text.Length > 0) &&
                    (System.Net.IPAddress.TryParse(this.ClientIPAddressComboBox.Text, out ClientIPAddress) == true) &&
                    (this.ClientPortTextBox.Text.Length > 0) &&
                    (System.Int32.TryParse(this.ClientPortTextBox.Text, out ClientPort) == true)) {
                    // use a custom endpoint...
                    this.TCPClient = new EE432.Net.TCP.TCPClient(ClientIPAddress, ClientPort);
                } else {
                    // use the system selected endpoint...
                    this.TCPClient = new EE432.Net.TCP.TCPClient();
                }
                this.cancellationTokenSource = new CancellationTokenSource();
                this.cancellationToken = this.cancellationTokenSource.Token;

                this.TCPClient.BeginTCPClientConnect(ServerIPAddress, ServerPort, cancellationToken);

                this.ConnectClientButton.Enabled = false;
                this.SendButton.Enabled = true;
                this.ServerIPAddressTextBox.Enabled = false;
                this.ServerPortTextBox.Enabled = false;
                this.ClientIPAddressComboBox.Enabled = false;
                this.ClientPortTextBox.Enabled = false;
                this.CloseButton.Enabled = true;
                this.SendButton.Enabled = true;
                this.SentTextBox.Enabled = true;

                // Note: Specific textbox associated with send/receive
                // this.TCPClient.DataSent += this.UpdateSentTextBox;
                this.TCPClient.DataSent += this.UpdateLogTextBox;

                // Note: general purpose log
                this.TCPClient.DataReceived += this.UpdateReceivedTextBox;
                this.TCPClient.DataReceived += this.UpdateLogTextBox;
                this.TCPClient.ConnectionChanged += this.UpdateLogTextBox;
            }
        }

        private void CloseButton_Click(object sender, EventArgs e) {
            if (cancellationTokenSource != null) {
                // cancellationTokenSource.Cancel(true);
                cancellationTokenSource.CancelAsync();

                this.ConnectClientButton.Enabled = true;
                this.SendButton.Enabled = false;
                this.CloseButton.Enabled = false;
                this.SentTextBox.Enabled = false;
                this.ServerIPAddressTextBox.Enabled = true;
                this.ServerPortTextBox.Enabled = true;
                this.ClientIPAddressComboBox.Enabled = true;
                this.ClientPortTextBox.Enabled = true;

                this.TCPClient.Dispose();
                // this.TCPClient = null;
            } else {
                // should just gracefully close...
            }
        }

        private void SendButton_Click(object sender, EventArgs e) {
            this.TCPClient.WriteAsync(this.SentTextBox.Text, cancellationToken);
        }

        private void UpdateSentTextBox(String EndPoint, EE432.Net.TCP.TCPClientEventArgs e) {
            this.SentTextBox.Text = EndPoint + ": " + e.data + "(" + e.metadata + ")" + Environment.NewLine;
        }

        private void UpdateReceivedTextBox(String EndPoint, EE432.Net.TCP.TCPClientEventArgs e) {
            this.ReceivedTextBox.Text = EndPoint + ": " + e.data + "(" + e.metadata + ")" + Environment.NewLine;
        }

        private void UpdateLogTextBox(String EndPoint, EE432.Net.TCP.TCPClientEventArgs e) {
            this.LogTextBox.Text = EndPoint + ": " + e.data + "(" + e.metadata + ")" + Environment.NewLine + this.LogTextBox.Text;
        }

        private void TCPClientForm_FormClosing(object sender, FormClosingEventArgs e) {
            CloseButton_Click(sender, e);
        }

        private void SentTextBox_KeyDown(object sender, KeyEventArgs e) {
            System.Console.WriteLine("SentTextBox_KeyDown");
            if (e.KeyCode == Keys.Enter) {
                this.SendButton_Click(sender, e);
            } else {
                // nothing yet...
            }
        }

        private void PingServerButton_Click(object sender, EventArgs e) {
            System.Net.IPAddress ServerIPAddress;
            System.Net.NetworkInformation.IPStatus Results;

            if (this.ServerIPAddressTextBox.Text.Length == 0) {
                this.OutputToolStripStatusLabel.Text = "Error: No Server IPAddress!";
            } else if (System.Net.IPAddress.TryParse(this.ServerIPAddressTextBox.Text, out ServerIPAddress) == false) {
                this.OutputToolStripStatusLabel.Text = "Error: No valid Server IPAddress!";
            } else {
                Results = EE432.Net.ICMP.ICMPManager.Send(ServerIPAddress);
                MessageBox.Show("Results: " + Results.ToString());
            }
        }
    }
}
