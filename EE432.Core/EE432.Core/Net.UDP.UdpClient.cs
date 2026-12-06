using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace EE432.Net.UDP {
    internal class UdpClient : System.Net.Sockets.UdpClient {

        public UdpClient(int port) : this(IPAddress.Any, port) {
            // nothing else to add yet...            
        }

        public UdpClient(IPAddress iPAddress, int port) : base(new IPEndPoint(iPAddress, port)) {
            this.EnableBroadcast = true;
        }

        public UdpClient(IPEndPoint iPEndPoint) : base(iPEndPoint) {
            this.EnableBroadcast = true;
        }

        public async Task BeginUDPClientListen(CancellationToken cancellationToken) {
            System.Boolean results = false;

            System.Console.WriteLine("Note: Calling BeginUDPClientListen...");

            cancellationToken.Register(this.CloseWithMessage);

            this.StartWithMessage();
            results = await this.ReadAsync(cancellationToken);
        }

        public async Task<bool> WriteAsync(IPAddress IPAddress, int Port, System.String data, CancellationToken cancellationToken) {
            return( await this.WriteAsync(new IPEndPoint(IPAddress, Port), SocketFlags.None, data, cancellationToken));
        }

        public async Task<bool> WriteAsync(IPEndPoint UdpEndPoint, SocketFlags socketFlags, System.String data, CancellationToken cancellationToken) {
            byte[] sendbuf;
            ArraySegment<byte> buffer;
            int results = 0;

            System.Console.WriteLine("Note: Starting WriteAsync!");
            if ((UdpEndPoint == null) || (UdpEndPoint.AddressFamily != AddressFamily.InterNetwork)) {
                Console.WriteLine("Error: Incorrect EndPoint provided!");
            } else if (data.Length == 0) {
                Console.WriteLine("Error: No Data provided!");
            } else {
                sendbuf = Encoding.ASCII.GetBytes(data);
                // System.Console.WriteLine("Sendto...");
                // results = this.SendTo(sendbuf, UdpEndPoint);

                buffer = new ArraySegment<byte>(sendbuf);
                System.Console.WriteLine("SendtoAsync...");

                // Note: This approach does not check to see if the Client socket is connected.  Just fire...
                results = await this.Client.SendToAsync(buffer, SocketFlags.None, UdpEndPoint, cancellationToken);

                //Console.WriteLine("Note: Message sent to " + UdpEndPoint.Address.ToString());
                System.Console.WriteLine("Bytes sent: " + results);
                System.Console.WriteLine("Data: " + data);
            }
            return (results > 0);
        }

        private async Task<bool> ReadAsync(CancellationToken cancellationToken) {
            System.Net.Sockets.UdpReceiveResult results;
            System.String data = "";
            System.Diagnostics.ProcessStartInfo ChildProcessStartInfo;
            System.Diagnostics.Process ChildProcess;

            while (cancellationToken.IsCancellationRequested == false) {
                results = await base.ReceiveAsync(cancellationToken);
                if (results.Buffer.Length > 0) {
                    data = System.Text.Encoding.UTF8.GetString(results.Buffer);

                    System.Console.WriteLine("Bytes received: " + results.Buffer.Length);
                    System.Console.WriteLine("Data: " + data);
                } else {
                    System.Console.WriteLine("Warning: Nothing in the buffer!");
                    break;
                }
            }
            this.Close();
            return (true);
        }

        private void StartWithMessage() {
            System.Console.WriteLine("Note: Attempting to listen!");
            // nothing yet...
        }

        private void CloseWithMessage() {
            System.Console.WriteLine("Note: Attempting to close!");
            this.Client.Close();
            this.Close();
            this.Dispose(true);
        }

    }
}
