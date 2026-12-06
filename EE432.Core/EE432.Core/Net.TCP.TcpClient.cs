using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace EE432.Net.TCP {
    public class TCPClient : System.Net.Sockets.TcpClient {

        public event TCPClientEvent? DataReceived;
        public event TCPClientEvent? DataSent;
        public event TCPClientEvent? ConnectionChanged;

        public TCPClient() : base() {
            // nothing more yet...
        }

        public TCPClient(System.Net.IPAddress ClientIPAddress, System.Int32 ClientPort) : base( new IPEndPoint(ClientIPAddress, ClientPort) ) {
            // nothing more yet...
        }

        public async Task<Boolean> BeginTCPClientConnect(System.Net.IPAddress ServerIPAddress, System.Int32 ServerPort, CancellationToken cancellationToken) {
            System.Boolean results = false;

            cancellationToken.Register(this.CloseWithMessage);

            if (this.Connected == false) {
                this.ConnectWithMessage(ServerIPAddress, ServerPort);
            }            

            results = await this.ReadAsync(cancellationToken);
            // ReadAsync(cancellationToken);            
            return(results);
        }

        public async Task<bool> WriteAsync(System.String data, CancellationToken cancellationToken) {
            System.Net.Sockets.NetworkStream networkStream;
            System.Byte[] buffer = new Byte[1024];
            // System.String Data = "";

            System.Console.WriteLine("Note: Starting WriteAsync!");
            if (this.Connected != true) {
                System.Console.WriteLine("Warning: Client not connected!");
            } else {
                System.Console.WriteLine("Note: Client connected!");
                try {
                    networkStream = this.GetStream();
                    buffer = System.Text.Encoding.ASCII.GetBytes(data);
                    networkStream.WriteAsync(buffer, 0, buffer.Length, cancellationToken);

                    System.Console.WriteLine("Bytes sent: " + buffer.Length);
                    System.Console.WriteLine("Data: " + data);

                    DataSent?.Invoke(this.Client.LocalEndPoint.ToString(), new TCPClientEventArgs("Sent", data));

                    // networkStream.Close();
                } catch (Exception ex) {
                    System.Console.WriteLine(ex.ToString());
                }
            }
            System.Console.WriteLine("Note: Ending WriteAsync!");
            return (true);
        }

        private async Task<bool> ReadAsync(CancellationToken cancellationToken) {
            System.Net.Sockets.NetworkStream networkStream;
            System.Byte[] buffer = new Byte[1024];
            System.String data = "";
            System.Int32 results = 0;
            System.Threading.Tasks.Task<Int32> ReadTask;

            System.Console.WriteLine("Note: Starting ReadAsync!");
            if (this.Connected != true) {
                System.Console.WriteLine("Warning: Client not connected!");
            } else {
                System.Console.WriteLine("Note: Client connected!");
                try {
                    networkStream = this.GetStream();
                    while ((cancellationToken.IsCancellationRequested == false) && (this.Connected == true)) {
                        results = await networkStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken);
                        if (results > 0) {
                            data = System.Text.Encoding.ASCII.GetString(buffer, 0, results);

                            System.Console.WriteLine("Bytes received: " + results);
                            System.Console.WriteLine("Data: " + data);

                            DataReceived?.Invoke(this.Client.LocalEndPoint.ToString(), new TCPClientEventArgs("Received", data)); 
                        } else {
                            break;
                        }
                    }
                    networkStream.Close();
                } catch (Exception ex) {
                    System.Console.WriteLine(ex.ToString());
                }
            }
            System.Console.WriteLine("Note: Ending ReadAsync!");
            return (true);
        }

        private void ConnectWithMessage(System.Net.IPAddress iPAddress, System.Int32 port) {
            System.Console.WriteLine("Note: Attempting to connect!");
            ConnectionChanged?.Invoke(this.Client.LocalEndPoint.ToString(), new TCPClientEventArgs("Connecting", System.DateTime.Now.ToString()));
            this.Connect(iPAddress, port);
        }

        private void CloseWithMessage() {
            // need to see if closing the NetworkStream is necessary.
            System.Console.WriteLine("Note: Attempting to close!");
            ConnectionChanged?.Invoke(this.Client.LocalEndPoint.ToString(), new TCPClientEventArgs("Closing", System.DateTime.Now.ToString()));
            this.Close();
            this.Dispose(true);
        }
    }

    // Consider EE432.Net.TCP.TCPClient vs. System.Net.Sockets.TcpClient 
    // public delegate void TCPClientEvent(EE432.Net.TCP.TCPClient TcpClient, TCPClientEventArgs e);
    // public delegate void TCPClientEvent(EndPoint LocalEndPoint, TCPClientEventArgs e);
    public delegate void TCPClientEvent(String LocalEndPoint, TCPClientEventArgs e);
    public class TCPClientEventArgs : System.EventArgs {

        public System.String metadata;
        public System.String data;
        public System.DateTime DateTime;

        public TCPClientEventArgs(String metadata, String data) {
            this.metadata = metadata;
            this.data = data;
            this.DateTime = System.DateTime.Now;
        }
    }

}
