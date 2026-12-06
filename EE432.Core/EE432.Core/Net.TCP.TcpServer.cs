using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace EE432.Net.TCP {
    public class TCPServer : System.Net.Sockets.TcpListener {

        public event TCPServerEvent? DataReceived;
        public event TCPServerEvent? DataSent;
        public event TCPServerEvent? StateChanged;
        public event TCPClientEvent? ConnectionChanged;

        public System.Collections.Generic.List<System.Net.Sockets.TcpClient> TCPClients = new List<TcpClient> ();

        public TCPServer(IPAddress localaddr, int port) : base(localaddr, port) {
            // nothing more yet...
        }
        public async Task BeginAcceptTCPClientAsync(CancellationToken cancellationToken) {
            System.Net.Sockets.TcpClient TCPClient;
            System.Boolean results = false;

            // cancellationToken.Register(this.Stop);            
            cancellationToken.Register(this.StopWithMessage);
            if (this.Active == false) {
                // this.Start();
                this.StartWithMessage();
            }

            System.Console.WriteLine("Note: Begin AcceptTCPClientAsync!");
            while (cancellationToken.IsCancellationRequested == false) {
                System.Console.WriteLine("Note: Running...");
                try {
                    TCPClient = await this.AcceptTcpClientAsync();                    
                    this.TCPClients.Add(TCPClient);
                    ConnectionChanged?.Invoke(TCPClient.Client.RemoteEndPoint.ToString(), new TCPClientEventArgs("Connecting", System.DateTime.Now.ToString()));
                    // TCPClient.LingerState = new LingerOption(true, 1);
                    System.Console.WriteLine("Note: Client accepted!");
                    // results = await ReadAsync(TCPClient, cancellationToken);
                    ReadAsync(TCPClient, cancellationToken);
                    // TCPClient.Close();
                    // System.Console.WriteLine("Note: Client terminated!");
                } catch (SocketException ex) {
                    System.Console.WriteLine(ex.ToString());
                } catch (Exception ex) {
                    System.Console.WriteLine(ex.ToString());
                }
            }
            System.Console.WriteLine("Note: End AcceptTCPClientAsync!");
        }

        public async Task<bool> DisconnectTCPClientAsync(String RemoteEndpoint) {
            // TODO: Need to write.  Also, consider a separate Cancellation token for each TCPClient and using EE432.Net.TCP.TCPClient Ughhhh
            return (true);
        }

        public async Task<bool> WriteAsync(System.String data, CancellationToken cancellationToken) {
            Boolean Results = false;
            // Consider additional validation...
            if (data == null) {
                System.Console.WriteLine("Error: No Data provided!");
            } else {
                foreach (System.Net.Sockets.TcpClient tcpClient in this.TCPClients) {
                    await this.WriteAsync(tcpClient, data, cancellationToken);
                }
                Results = true;
            }
            return (Results); // Need to work on this...
        }

        public async Task<bool> WriteAsync(System.String RemoteEndPoint, System.String data, CancellationToken cancellationToken) {            
            Boolean Results = false;
            int index = 0;
            // Consider additional validation...reference the V4 project
            // search through the list of connected clients to find the one with the matching endpoint and send a message.
            if ((RemoteEndPoint == null) || (RemoteEndPoint.Length == 0)) {
                System.Console.WriteLine("Error: No RemoteEndpoint provided!");
            } else {
                while (index < this.TCPClients.Count) {
                    // assume only one matching endpoint...
                    if (System.String.Compare(TCPClients[index].Client.RemoteEndPoint.ToString(), RemoteEndPoint, true) == 0) {
                        await this.WriteAsync(TCPClients[index], data, cancellationToken);
                        Results = true;
                        break;
                    } else {
                        index++;
                    }
                }                
            }
            return (Results); 
        }
        public async Task<bool> WriteAsync(System.Net.Sockets.TcpClient tcpClient, System.String data, CancellationToken cancellationToken) {
            System.Net.Sockets.NetworkStream networkStream;
            System.Byte[] buffer = new Byte[1024];            

            System.Console.WriteLine("Note: Starting WriteAsync!");
            if (tcpClient.Connected != true) {
                System.Console.WriteLine("Warning: Client not connected!");
            } else {
                System.Console.WriteLine("Note: Client connected!");
                try {
                    networkStream = tcpClient.GetStream();
                    buffer = System.Text.Encoding.ASCII.GetBytes(data);
                    await networkStream.WriteAsync(buffer, 0, buffer.Length, cancellationToken);

                    System.Console.WriteLine("Bytes sent: " + buffer.Length);
                    System.Console.WriteLine("Data: " + data);

                    DataSent?.Invoke(tcpClient.Client.RemoteEndPoint.ToString(), new TCPServerEventArgs("Sent", data));
                    // networkStream.Close();
                } catch (Exception ex) {
                    System.Console.WriteLine(ex.ToString());
                }
            }
            System.Console.WriteLine("Note: Ending WriteAsync!");
            return (true); // Need to work on this... 
            //Seperate...there needs to be more awaits. Some processes are running before I want them to. *
        }
        private async Task<bool> ReadAsync(System.Net.Sockets.TcpClient tcpClient, CancellationToken cancellationToken) {
            System.Net.Sockets.NetworkStream networkStream;
            System.Byte[] buffer = new Byte[1024];
            System.String data = "";
            System.Int32 results = 0;
            System.Threading.Tasks.Task<Int32> ReadTask;

            System.Console.WriteLine("Note: Starting ReadAsync!");
            if (tcpClient.Connected != true) {
                System.Console.WriteLine("Warning: Client not connected!");
            } else {
                System.Console.WriteLine("Note: Client connected!");
                try {
                    networkStream = tcpClient.GetStream();
                    while ((cancellationToken.IsCancellationRequested == false) && (tcpClient.Connected == true)) {
                        results = await networkStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken);
                        if (results > 0) {
                            data = System.Text.Encoding.ASCII.GetString(buffer, 0, results);

                            System.Console.WriteLine(tcpClient.Client.RemoteEndPoint.ToString());
                            System.Console.WriteLine("Bytes received: " + results);
                            System.Console.WriteLine("Data: " + data);

                            DataReceived?.Invoke(tcpClient.Client.RemoteEndPoint.ToString(), new TCPServerEventArgs("Received", data));
                        } else {
                            break;
                        }
                    }
                    networkStream.Close();
                    this.TCPClients.Remove(tcpClient);
                } catch (Exception ex) {
                    System.Console.WriteLine(ex.ToString());
                }
            }
            System.Console.WriteLine("Note: Ending ReadAsync!");
            return (true);
        }

        private void StartWithMessage() {
            System.Console.WriteLine("Note: Starting...");
            StateChanged?.Invoke(this.Server.LocalEndPoint.ToString(), new TCPServerEventArgs("Starting", System.DateTime.Now.ToString()));
            this.Start();
        }

        private void StopWithMessage() {
            System.Console.WriteLine("Note: Stopping...");
            StateChanged?.Invoke(this.Server.LocalEndPoint.ToString(), new TCPServerEventArgs("Stopping", System.DateTime.Now.ToString()));
            foreach (System.Net.Sockets.TcpClient tcpClient in this.TCPClients) {
                ConnectionChanged?.Invoke(tcpClient.Client.RemoteEndPoint.ToString(), new TCPClientEventArgs("Closing", System.DateTime.Now.ToString()));
                tcpClient.Close();
                // tcpClient.Dispose();
            }
            this.TCPClients.Clear();
            this.Stop();
        }
    }

    public delegate void TCPServerEvent(String EndPoint, TCPServerEventArgs e);

    public class TCPServerEventArgs : System.EventArgs {

        public System.String Metadata;
        public System.String Data;
        public System.DateTime DateTime;

        public TCPServerEventArgs(String metadata, String data) {
            this.Metadata = metadata;
            this.Data = data;
            this.DateTime = System.DateTime.Now;
        }
    }

}
