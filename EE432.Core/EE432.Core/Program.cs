using EE432.Net.TCP;
using EE432.Net.UDP;
using System.ComponentModel.Design;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading;

namespace EE432.NetworkDemo {
    internal class Program {
        // static void Main(string[] args) {
        static async Task Main(string[] args) {
            int index;

            System.Console.WriteLine("Count: " + args.Length);
            for (index = 0; index < args.Length; index++) {
                System.Console.WriteLine("args[ : " + index + " ] = " + args[ index ]);
            }

            // System.Console.WriteLine(System.Reflection.Assembly.GetExecutingAssembly().FullName);
            // System.Console.WriteLine(AppDomain.CurrentDomain);
            // System.Console.WriteLine(System.Reflection.Assembly.GetEntryAssembly().Location);
            // System.Console.WriteLine(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
            // System.Console.WriteLine(System.Reflection.Assembly.GetExecutingAssembly());
            System.Console.WriteLine(System.AppDomain.CurrentDomain.FriendlyName);
            if (args.Length == 0) {
                Help();
            } else if ((args.Length == 3) && (System.String.Compare(args[0], "/TCPServer", true) == 0)) {
                System.Net.IPAddress IPAddress = System.Net.IPAddress.Parse(args[1]); // System.Net.IPAddress.Parse("127.0.0.1")
                int port = int.Parse(args[2]);
                EE432.Net.TCP.TCPServer TCPServer = new EE432.Net.TCP.TCPServer(IPAddress, port);
                System.Threading.CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
                // System.Threading.CancellationToken cancellationToken = new System.Threading.CancellationToken();
                System.Threading.CancellationToken cancellationToken;
                System.String feedback;
                System.Boolean done = false;

                cancellationToken = cancellationTokenSource.Token;
                // TCPServer.Start();
                // await TCPServer.BeginAcceptTCPClientAsync(cancellationToken);
                TCPServer.BeginAcceptTCPClientAsync(cancellationToken);
                do {
                    System.Console.WriteLine("Type 'exit' to quit!");
                    feedback = System.Console.ReadLine();

                    if (System.String.Compare(feedback, "exit", true) != 0) {
                        foreach (System.Net.Sockets.TcpClient tcpClient in TCPServer.TCPClients) {
                            TCPServer.WriteAsync(tcpClient, feedback, cancellationToken);
                        }
                    } else {
                        done = true;
                    }

                } while (done == false);
                cancellationTokenSource.Cancel(false);
            } else if ((args.Length == 5) && (System.String.Compare(args[0], "/TCPClient", true) == 0)) {
                System.Net.IPAddress ServerIPAddress = System.Net.IPAddress.Parse(args[1]); // System.Net.IPAddress.Parse("127.0.0.1")
                int ServerPort = int.Parse(args[2]);
                System.Net.IPAddress ClientIPAddress = System.Net.IPAddress.Parse(args[3]);
                int ClientPort = int.Parse(args[4]);


                EE432.Net.TCP.TCPClient TCPClient = new EE432.Net.TCP.TCPClient( ClientIPAddress, ClientPort );

                System.Threading.CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
                // System.Threading.CancellationToken cancellationToken = new System.Threading.CancellationToken();
                System.Threading.CancellationToken cancellationToken;
                System.String feedback;
                System.Boolean done = false;


                // TCPClient.Connect(IPAddress, port);
                cancellationToken = cancellationTokenSource.Token;
                // await TCPClient.BeginTCPClientConnect(IPAddress, port, cancellationToken);
                TCPClient.BeginTCPClientConnect(ServerIPAddress, ServerPort, cancellationToken);
                do {
                    System.Console.WriteLine("Type 'exit' to quit!");
                    feedback = System.Console.ReadLine();
                    if (System.String.Compare(feedback, "exit", true) != 0) {
                        await TCPClient.WriteAsync(feedback, cancellationToken);
                    } else {
                        done = true;
                    }
                } while (done == false);
                cancellationTokenSource.Cancel(false);
            } else if ((args.Length == 4) && (System.String.Compare(args[0], "/UDPBroadcaster", true) == 0)) {
                System.Net.IPAddress IPAddress = System.Net.IPAddress.Parse(args[1]);
                System.Net.IPAddress SubnetMask = IPAddress.Parse(args[2]);
                int port = int.Parse(args[3]);

                System.Net.IPAddress Broadcast = EE432.Net.UDP.UdpBroadcaster.GetBroadCast(IPAddress, SubnetMask);
                EE432.Net.UDP.UdpBroadcaster UdpBroadcaster = new EE432.Net.UDP.UdpBroadcaster();
                System.Threading.CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
                System.Threading.CancellationToken cancellationToken;
                System.String feedback;
                System.Boolean done = false;

                cancellationToken = cancellationTokenSource.Token;
                do {
                    System.Console.WriteLine("Type 'exit' to quit!");
                    feedback = System.Console.ReadLine();

                    if (System.String.Compare(feedback, "exit", true) != 0) {
                        UdpBroadcaster.BroadcastAsync(Broadcast, port, feedback, cancellationToken);
                    } else {
                        done = true;
                    }

                } while (done == false);
                cancellationTokenSource.Cancel(false);
            } else if ((args.Length == 2) && (System.String.Compare(args[0], "/UDPListener", true) == 0)) {
                int port = int.Parse(args[1]);
                EE432.Net.UDP.UdpListener UDPListener = new EE432.Net.UDP.UdpListener(port);

                System.Threading.CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
                System.Threading.CancellationToken cancellationToken;
                System.String feedback;
                System.Boolean done = false;

                cancellationToken = cancellationTokenSource.Token;
                UDPListener.BeginUDPClientListen(cancellationToken);

                System.Console.WriteLine("Note: Waiting for incoming UDP Broadcast.");
                System.Console.WriteLine("IPAddress: Any");
                System.Console.WriteLine("Port: " + port);

                System.Console.WriteLine("Type 'exit' to quit!");
                feedback = System.Console.ReadLine();
                do {
                    if (System.String.Compare(feedback, "exit", true) != 0) {
                        // nothing yet...
                        System.Console.WriteLine("Note: Sorry, this tool can not send!");
                    } else {
                        done = true;
                    }

                } while (done == false);
                cancellationTokenSource.Cancel(false);
            } else if ((args.Length == 3) && (System.String.Compare(args[0], "/UDPListener", true) == 0)) {
                System.Net.IPAddress IPAddress = System.Net.IPAddress.Parse(args[1]);
                int port = int.Parse(args[2]);
                EE432.Net.UDP.UdpListener UDPListener = new EE432.Net.UDP.UdpListener(IPAddress, port);

                System.Threading.CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
                System.Threading.CancellationToken cancellationToken;
                System.String feedback;
                System.Boolean done = false;

                cancellationToken = cancellationTokenSource.Token;
                UDPListener.BeginUDPClientListen(cancellationToken);

                do {
                    System.Console.WriteLine("Note: Waiting for incoming UDP Broadcast.");
                    System.Console.WriteLine("IPAddress: Any");
                    System.Console.WriteLine("Port: " + port);

                    System.Console.WriteLine("Type 'exit' to quit!");
                    feedback = System.Console.ReadLine();

                    if (System.String.Compare(feedback, "exit", true) != 0) {
                        // nothing yet...
                    } else {
                        done = true;
                    }

                } while (done == false);
                cancellationTokenSource.Cancel(false);
            } else if ((args.Length == 3) && (System.String.Compare(args[0], "/UDPClient", true) == 0)) {
                System.Net.IPAddress LocalIPAddress = System.Net.IPAddress.Parse(args[1]);
                System.Net.IPAddress RemoteIPAddress;
                int LocalPort = int.Parse(args[2]);
                int RemotePort;
                EE432.Net.UDP.UdpClient UDPClient = new EE432.Net.UDP.UdpClient(LocalIPAddress, LocalPort);

                System.Threading.CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
                System.Threading.CancellationToken cancellationToken;
                System.String feedback;
                System.Boolean done = false;

                String[] Chunks;
                String Message;

                cancellationToken = cancellationTokenSource.Token;
                UDPClient.BeginUDPClientListen(cancellationToken);

                System.Console.WriteLine("Note: Waiting for incoming UDP Message.");
                System.Console.WriteLine("IPAddress: " + LocalIPAddress.ToString());
                System.Console.WriteLine("Port: " + LocalPort);

                System.Console.WriteLine("<IPAddress> <Port> <Message>");
                System.Console.WriteLine("Type 'exit' to quit!");
                do {

                    feedback = System.Console.ReadLine();

                    if (System.String.Compare(feedback, "exit", true) == 0) {
                        done = true;
                    } else if ((Chunks = feedback.Split(" ")).Length < 3) {
                        System.Console.WriteLine("Error: Must provide <IPAddress> <Port> <Message>!");
                    } else {
                        try {
                            RemoteIPAddress = IPAddress.Parse(Chunks[0]);
                            RemotePort = Int32.Parse(Chunks[1]);
                            Message = "";
                            for (index = 2; index < Chunks.Length - 1; index++) {
                                Message += Chunks[index] + " ";
                            }
                            Message += Chunks[index];
                            UDPClient.WriteAsync(RemoteIPAddress, RemotePort, Message, cancellationToken);
                        } catch (Exception ex) {
                            System.Console.WriteLine("Error: Failed to parse line!");
                            System.Console.WriteLine(ex.ToString());
                        }
                    }

                } while (done == false);
                cancellationTokenSource.Cancel(false);
            } else if ((args.Length == 3) && (System.String.Compare(args[0], "/UDPBot", true) == 0)) {
                System.Net.IPAddress IPAddress = System.Net.IPAddress.Parse(args[1]);
                int port = int.Parse(args[2]);
                EE432.Net.UDP.UdpBot UDPBot = new EE432.Net.UDP.UdpBot(IPAddress, port);

                System.Threading.CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
                System.Threading.CancellationToken cancellationToken;
                System.String feedback;
                System.Boolean done = false;

                cancellationToken = cancellationTokenSource.Token;
                UDPBot.BeginUDPBotListen(cancellationToken);

                do {
                    System.Console.WriteLine("Note: Waiting for incoming UDP Broadcast.");
                    System.Console.WriteLine("IPAddress: Any");
                    System.Console.WriteLine("Port: " + port);

                    System.Console.WriteLine("Type 'exit' to quit!");
                    feedback = System.Console.ReadLine();

                    if (System.String.Compare(feedback, "exit", true) != 0) {
                        // nothing yet...
                    } else {
                        done = true;
                    }

                } while (done == false);
                cancellationTokenSource.Cancel(false);
            } else if ((args.Length == 3) && (System.String.Compare(args[0], "/GetBroadCast", true) == 0)) {
                IPAddress IPAddress = IPAddress.Parse(args[1]);
                IPAddress SubnetMask = IPAddress.Parse(args[2]);
                IPAddress Broadcast = EE432.Net.UDP.UdpBroadcaster.GetBroadCast(IPAddress, SubnetMask);

                System.Console.WriteLine("IPAddress: " + IPAddress.ToString());
                System.Console.WriteLine("SubnetMask: " + SubnetMask.ToString());
                System.Console.WriteLine("Broadcast: " + Broadcast.ToString());
            } else if ((args.Length == 2) && (System.String.Compare(args[0],"/ICMP", true) == 0)) {
                IPAddress IPAddress = IPAddress.Parse(args[1]);
                IPStatus IPStatus;
                String Output = "";

                // IPStatus = EE432.Net.ICMP.ICMPManager.Send(IPAddress);
                IPStatus = EE432.Net.ICMP.ICMPManager.Send(IPAddress, ref Output);
                // System.Console.WriteLine( "IPStatus: " + IPStatus.ToString());
                System.Console.WriteLine( Output );

            } else {
                Help();
            }
        }

        private static void Help() {
            System.Console.WriteLine("Examples:");
            System.Console.WriteLine("EE432.Core.exe         /TCPServer <IPAddress> <Port>");
            System.Console.WriteLine("EE432.Core.exe         /TCPClient <ServerIPAddress> <ServerPort> <ClientIPAddress> <ClientPort>");
            System.Console.WriteLine("EE432.Core.exe         /UDPBroadcaster <IPAddress> <SubnetMask> <Port>");
            System.Console.WriteLine("EE432.Core.exe         /UDPListener <Port>");
            System.Console.WriteLine("EE432.Core.exe         /UDPListener <IPAddress> <Port>");
            System.Console.WriteLine("EE432.Core.exe         /UDPClient <IPAddress> <Port>");
            System.Console.WriteLine("EE432.Core.exe         /UDPBot <IPAddress> <Port>");
            System.Console.WriteLine("EE432.Core.exe         /GetBroadCast <IPAddress> <SubnetMask>");
            System.Console.WriteLine("EE432.Core.exe         /ICMP <IPAddress>");
        }
    }
}

