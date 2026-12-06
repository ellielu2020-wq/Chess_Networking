using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace EE432.Net.UDP {
    internal class UdpListener : System.Net.Sockets.UdpClient {

        public UdpListener(int port) : this(IPAddress.Any, port) {
            // nothing else to add yet...            
        }

        public UdpListener(IPAddress iPAddress, int port) : base(new IPEndPoint(iPAddress, port)) {
            this.EnableBroadcast = true;
        }

        public UdpListener(IPEndPoint iPEndPoint) : base(iPEndPoint) {
            this.EnableBroadcast = true;
        }


        public async Task BeginUDPClientListen(CancellationToken cancellationToken) {
            System.Boolean results = false;

            System.Console.WriteLine("Note: Calling BeginUDPClientListen...");

            cancellationToken.Register(this.CloseWithMessage);

            this.StartWithMessage();
            results = await this.ReadAsync(cancellationToken);
        }

        //public async Task<bool> WriteAsync(System.String Data, IPEndPoint iPEndPoint, CancellationToken cancellationToken) {
        //    int results = 0;
        //    System.Byte[] buffer = new byte[1024];

        //    if ((Data == null) || (Data.Length == 0)) {

        //    } else if (iPEndPoint == null) {

        //    } else {
        //        buffer = System.Text.Encoding.ASCII.GetBytes(Data);
        //        results = await base.SendAsync(new ReadOnlyMemory<Byte>(buffer), iPEndPoint, cancellationToken);
        //    }
        //    return (results > 0);
        //}

        private async Task<bool> ReadAsync(CancellationToken cancellationToken) {
            System.Net.Sockets.UdpReceiveResult results;
            System.String data = "";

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
