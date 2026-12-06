using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EE432.Net.TCP {
    public partial class TCPServerForm : Form {

        private EE432.Net.TCP.TCPServer TCPServer;
        private System.Threading.CancellationTokenSource cancellationTokenSource;
        private System.Threading.CancellationToken cancellationToken;

        public TCPServerForm() {
            InitializeComponent();

            this.ServerIPAddressTextBox.Text = "127.0.0.1";
            this.ServerPortTextBox.Text = "10000";

            try {
                this.EndPointListBox.Items.Clear();

            } catch (Exception ex) {
                System.Console.WriteLine(ex.ToString());
            }

            this.OutputToolStripStatusLabel.Text = "Note: Settings loaded...";
        }

        private void TCPServerForm_Load(object sender, EventArgs e) {
            // nothing yet...
        }

        private void StartServerButton_Click(object sender, EventArgs e) {
            IPAddress ServerIPAddress;
            System.Int32 ServerPort = 0;

            if (this.ServerIPAddressTextBox.Text.Length == 0) {
                this.OutputToolStripStatusLabel.Text = "Error: No Server IPAddress!";
            } else if (this.ServerPortTextBox.Text.Length == 0) {
                this.OutputToolStripStatusLabel.Text = "Error: No Server Port!";
            } else if (System.Net.IPAddress.TryParse(this.ServerIPAddressTextBox.Text, out ServerIPAddress) == false) {
                this.OutputToolStripStatusLabel.Text = "Error: No valid Server IPAddress!";
            } else if ((System.Int32.TryParse(this.ServerPortTextBox.Text, out ServerPort) == false) || (ServerPort < 0)) {
                this.OutputToolStripStatusLabel.Text = "Error: No valid Server Port!";
            } else {
                this.TCPServer = new EE432.Net.TCP.TCPServer(ServerIPAddress, ServerPort);

                this.cancellationTokenSource = new CancellationTokenSource();
                this.cancellationToken = this.cancellationTokenSource.Token;

                this.TCPServer.BeginAcceptTCPClientAsync(cancellationToken);

                this.TCPServer.ConnectionChanged += TCPServer_ConnectionChanged;
                this.TCPServer.DataReceived += TCPServer_DataReceived;
                this.TCPServer.DataSent += TCPServer_DataSent;
                this.TCPServer.StateChanged += TCPServer_StateChanged;

                // TODO: Consider adding an event...
                this.OutputToolStripStatusLabel.Text = "Note: Server started...";
            }
        }

        private void StopServerButton_Click(object sender, EventArgs e) {
            if (cancellationTokenSource != null) {
                cancellationTokenSource.CancelAsync();

                this.TCPServer.Dispose();
            } else {
                // should just gracefully close...
            }

            // TODO: Consider adding an event...
            this.OutputToolStripStatusLabel.Text = "Note: Server stopped...";
        }

        private void DisconnectClientButton_Click(object sender, EventArgs e) {

        }

        private void SendAllButton_Click(object sender, EventArgs e) {
            System.String Data = this.SentTextBox.Text;
            this.TCPServer.WriteAsync(Data, cancellationToken);
        }

        private void SendSelectedButton_Click(object sender, EventArgs e) {
            System.String Data = this.SentTextBox.Text;
            if (this.EndPointListBox.SelectedItems.Count > 0) {
                this.OutputToolStripStatusLabel.Text = "Note: " + this.EndPointListBox.SelectedItems.Count + " Endpoint(s) selected!";
                foreach (Object SelectedItem in this.EndPointListBox.SelectedItems) {
                    this.TCPServer.WriteAsync(SelectedItem.ToString(), Data, cancellationToken);
                }
            } else {
                this.OutputToolStripStatusLabel.Text = "Error: Please select Endpoint(s)!";
            }
        }

        private void EndPointListBox_SelectedIndexChanged(object sender, EventArgs e) {
            // Nothing yet...
        }

        private void TCPServer_DataSent(string EndPoint, EE432.Net.TCP.TCPServerEventArgs e) {
            this.SentTextBox.Text = EndPoint + ": " + e.Data + "(" + e.Metadata + ")" + Environment.NewLine;
        }

        private void TCPServer_DataReceived(string EndPoint, EE432.Net.TCP.TCPServerEventArgs e) {
            this.ReceivedTextBox.Text = EndPoint + ": " + e.Data + "(" + e.Metadata + ")" + Environment.NewLine;
        }

        private void TCPServer_StateChanged(string EndPoint, EE432.Net.TCP.TCPServerEventArgs e) {
            this.LogTextBox.Text = EndPoint + ": " + e.Data + "(" + e.Metadata + ")" + Environment.NewLine + this.LogTextBox.Text;

            this.EndPointListBox.Items.Clear();
            if ((this.TCPServer != null) && (this.TCPServer.Server.IsBound == true)) {
                foreach (TCPClient TCPClient in this.TCPServer.TCPClients) {
                    // Consider leveraging TCPServerEventArgs + logic
                    this.EndPointListBox.Items.Add(TCPClient.Client.RemoteEndPoint.ToString());
                }
            } else {
                // Server is down, nothing to add
            }
        }

        private void TCPServer_ConnectionChanged(string EndPoint, EE432.Net.TCP.TCPClientEventArgs e) {
            this.LogTextBox.Text = EndPoint + ": " + e.data + "(" + e.metadata + ")" + Environment.NewLine + this.LogTextBox.Text;

            this.EndPointListBox.Items.Clear();
            if ((this.TCPServer != null) && (this.TCPServer.Server.IsBound == true)) {
                foreach (System.Net.Sockets.TcpClient TcpClient in this.TCPServer.TCPClients) {
                    this.EndPointListBox.Items.Add(TcpClient.Client.RemoteEndPoint.ToString());
                }
            } else {
                // Server is down, nothing to add
            }
        }

    }
}
