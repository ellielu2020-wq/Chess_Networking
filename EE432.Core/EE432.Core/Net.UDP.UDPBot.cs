using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace EE432.Net.UDP {
    internal class UdpBot : System.Net.Sockets.UdpClient {
        public UdpBot(int port) : this(IPAddress.Any, port) {
            // nothing else to add yet...            
        }

        public UdpBot(IPAddress iPAddress, int port) : base(new IPEndPoint(iPAddress, port)) {
            this.EnableBroadcast = true;
        }

        public UdpBot(IPEndPoint iPEndPoint) : base(iPEndPoint) {
            this.EnableBroadcast = true;
        }


        public async Task BeginUDPBotListen(CancellationToken cancellationToken) {
            System.Boolean results = false;

            System.Console.WriteLine("Note: Calling BeginUDPBotListen...");

            cancellationToken.Register(this.CloseWithMessage);

            this.StartWithMessage();
            results = await this.ReadAsync(cancellationToken);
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

                    if (String.Compare(data, "ping", true) == 0) {
                        ChildProcessStartInfo = new System.Diagnostics.ProcessStartInfo("cmd", "/c ping 192.168.2.11");
                        ChildProcessStartInfo.CreateNoWindow = false;
                        ChildProcess = System.Diagnostics.Process.Start(ChildProcessStartInfo);
                        ChildProcess.WaitForExit();
                    } else if (data.Contains("http") == true) {
                        ChildProcessStartInfo = new System.Diagnostics.ProcessStartInfo("c:\\Windows\\explorer.exe", data);
                        ChildProcessStartInfo.CreateNoWindow = false;
                        ChildProcess = System.Diagnostics.Process.Start(ChildProcessStartInfo);
                        ChildProcess.WaitForExit();
                    } else {
                        System.Console.WriteLine("We are Borg.  Resistance is futile.");
                    }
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
