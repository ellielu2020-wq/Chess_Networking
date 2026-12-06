using System;
using System.IO.Ports;
using System.Threading;

namespace EEnnn.IO.Serial {

    public class SerialPortManager {
        
        public async static void SerialPortDemo(string[] args) {
            System.Console.WriteLine("Count: " + args.Length);
            for (int i = 0; i < args.Length; i++) {
                System.Console.WriteLine("args[ " + i + "] = " + args[i]);
            }

            if (args.Length <= 0) {
                help();
            } else if ((args.Length == 2) && (String.Compare(args[0], "/SerialPortManager", true) == 0) && 
                (String.Compare(args[1], "/GetPortNames", true) == 0)) {

                String[] Results = EEnnn.IO.Serial.SerialPortManager.GetPortNames();

                foreach (String Result in Results) {
                    System.Console.WriteLine(Result);
                }
            } else if ((args.Length == 3) && (String.Compare(args[0], "/SerialPortManager", true) == 0) && 
                (String.Compare(args[1], "/Connect", true) == 0)) {

                String PortName = args[2];
                // SerialPortManager SerialPortManager = new SerialPortManager("COM10", 9600, System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One);
                SerialPortManager SerialPortManager = new SerialPortManager(PortName, 9600, System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One);
                System.Threading.CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
                System.Threading.CancellationToken cancellationToken;
                System.String feedback;
                System.Boolean done = false;

                cancellationToken = cancellationTokenSource.Token;

                SerialPortManager.BeginConnect(cancellationToken);
                // SerialPortManager.ReadLineAsync(cancellationToken);
                do {
                    System.Console.WriteLine("Type 'exit' to quit!");
                    feedback = System.Console.ReadLine();
                    if (System.String.Compare(feedback, "exit", true) != 0) {
                        // await TCPClient.WriteAsync(feedback, cancellationToken);
                        await SerialPortManager.WriteLineAsync(feedback, cancellationToken);
                        // await SerialPortManager.WriteAndReadLineAsync(feedback, cancellationToken);
                    } else {
                        done = true;
                    }
                } while (done == false);
                cancellationTokenSource.Cancel(false);
            } else if ((args.Length == 3) && (String.Compare(args[0], "/SerialPortManager", true) == 0) && 
                (String.Compare(args[1], "/ConnectAndCollect", true) == 0)) {
                String PortName = args[2];
                // SerialPortManager SerialPortManager = new SerialPortManager("COM10", 9600, System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One);
                SerialPortManager SerialPortManager = new SerialPortManager(PortName, 9600, System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One);
                System.Threading.CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
                System.Threading.CancellationToken cancellationToken;
                System.String feedback;
                System.Boolean done = false;

                cancellationToken = cancellationTokenSource.Token;

                SerialPortManager.BeginConnectAndCollect(cancellationToken);
                // SerialPortManager.ReadLineAsync(cancellationToken);
                do {
                    System.Console.WriteLine("Type 'exit' to quit!");
                    feedback = System.Console.ReadLine();
                    if (System.String.Compare(feedback, "exit", true) != 0) {
                        // await TCPClient.WriteAsync(feedback, cancellationToken);
                        await SerialPortManager.WriteLineAsync(feedback, cancellationToken);
                        // await SerialPortManager.WriteAndReadLineAsync(feedback, cancellationToken);
                    } else {
                        done = true;
                    }
                } while (done == false);
                cancellationTokenSource.Cancel(false);

            } else {
                help();
            }
        }

        public static void help() {
            // Use a little reflection instead of hardcoding the name of the executable
            System.String ExecutableName = System.AppDomain.CurrentDomain.FriendlyName;

            System.Console.WriteLine("Usage (SerialPortManager):");
            System.Console.WriteLine(ExecutableName + " /SerialPortManager /GetPortNames");
            System.Console.WriteLine(ExecutableName + " /SerialPortManager /Connect PortName");            
            System.Console.WriteLine(ExecutableName + " /SerialPortManager /ConnectAndCollect PortName");
        }

        public static String[] GetPortNames() {
            // 'Android' 21.0 and later
            String[] results;

            results = System.IO.Ports.SerialPort.GetPortNames();

            return (results);
        }

        private System.IO.Ports.SerialPort SerialPort {  get; }

        public SerialPortManager(String PortName, Int32 BaudRate, System.IO.Ports.Parity Parity, int DataBits, System.IO.Ports.StopBits StopBits) {
            // this.SerialPort = new SerialPort(PortName,B);
            if ((PortName == null) || (PortName.Length == 0)) {
                throw new ArgumentNullException("Error: Invalid Portname!");
            } else if ((DataBits < 5) || (DataBits > 8)) {
                throw new ArgumentOutOfRangeException("Error: Invalid DataBits!");
            } else {
                this.SerialPort = new SerialPort(PortName, BaudRate, Parity, DataBits, StopBits);               
                this.SerialPort.DtrEnable = true; // Note: Apparently false by default?  Need to investigate more...

                // If you would like to use the DataReceived event/event handler
                // this.SerialPort.DataReceived += new SerialDataReceivedEventHandler(this.DataReceivedHandler);
            }                        
        }

        public async Task<bool> BeginConnect(CancellationToken cancellationToken) {
            System.Boolean Results = false;

            cancellationToken.Register(this.CloseWithMessage);

            if (this.SerialPort == null) {
                throw new InvalidOperationException("Error: Invalid SerialPort!");
            } else if (this.SerialPort.IsOpen == false) {
                this.ConnectWithMessage();                
            } else {
                // nothing yet...
            }

            Results = await this.ReadAsync(cancellationToken);
            // Results = await this.ReadLineAsync(cancellationToken); // Used to build bigger message perhaps with raising an event

            return (Results);
        }

        public async Task<bool> BeginConnectAndCollect(CancellationToken cancellationToken) {
            System.Boolean Results = false;

            cancellationToken.Register(this.CloseWithMessage);

            if (this.SerialPort == null) {
                throw new InvalidOperationException("Error: Invalid SerialPort!");
            } else if (this.SerialPort.IsOpen == false) {
                this.ConnectWithMessage();                
            } else {
                // nothing yet...
            }

            // Results = await this.ReadAsync(cancellationToken);
            Results = await this.ReadLineAsync(cancellationToken); // Used to build bigger message perhaps with raising an event

            return (Results);
        }

        public async Task<bool> WriteAsync(System.String data, CancellationToken cancellationToken) {
            System.IO.Stream SerialStream;
            System.Byte[] buffer = new Byte[1024];

            System.Console.WriteLine("Note: Starting WriteAsync!");
            if (this.SerialPort.IsOpen != true) {
                System.Console.WriteLine("Warning: SerialPort not open!");
            } else {
                System.Console.WriteLine("Note: SerialPort open!");
                try {
                    SerialStream = this.SerialPort.BaseStream;
                    buffer = System.Text.Encoding.ASCII.GetBytes(data);

                    SerialStream.WriteAsync(buffer, 0, buffer.Length, cancellationToken);

                    System.Console.WriteLine("Bytes sent: " + buffer.Length);
                    System.Console.WriteLine("Data: " + data);
                } catch (Exception ex) {
                    System.Console.WriteLine(ex.ToString());
                }

            }
            System.Console.WriteLine("Note: Ending WriteAsync!");
            return (true);
        }

        public async Task<bool> WriteLineAsync(System.String data, CancellationToken cancellationToken) {
            System.IO.Stream SerialStream;
            System.Byte[] buffer = new Byte[1024];

            System.Console.WriteLine("Note: Starting WriteAsync!");
            if (this.SerialPort.IsOpen != true) {
                System.Console.WriteLine("Warning: SerialPort not open!");
            } else {
                System.Console.WriteLine("Note: SerialPort open!");
                try {
                    SerialStream = this.SerialPort.BaseStream;
                    data += '\n';
                    buffer = System.Text.Encoding.ASCII.GetBytes(data);

                    SerialStream.WriteAsync(buffer, 0, buffer.Length, cancellationToken);

                    System.Console.WriteLine("Bytes sent: " + buffer.Length);
                    System.Console.WriteLine("Data: " + data);
                } catch (Exception ex) {
                    System.Console.WriteLine(ex.ToString());
                }

            }
            System.Console.WriteLine("Note: Ending WriteAsync!");
            return (true);
        }

        public async Task<bool> ReadAsync(CancellationToken cancellationToken) {
            System.IO.Stream SerialStream;
            System.Byte[] buffer = new Byte[1024];
            System.String data = "";
            System.Int32 results = 0;

            System.Console.WriteLine("Note: Starting ReadAsync!");
            try {
                SerialStream = this.SerialPort.BaseStream;
                while ((cancellationToken.IsCancellationRequested == false) && (this.SerialPort.IsOpen == true)) { 
                    results = await SerialStream.ReadAsync(buffer, 0, buffer.Length,cancellationToken);
                    if ( results > 0 ) {
                        data = System.Text.Encoding.ASCII.GetString(buffer, 0, results);

                        System.Console.WriteLine("Bytes received: " + results);
                        System.Console.WriteLine("Data: " + data);
                    } else {
                        break;
                    }
                }
                SerialStream.Close();
                // this.SerialPort.Close();
            } catch (Exception ex) {
                System.Console.WriteLine(ex.ToString());
            }

            return (true);
        }

        public async Task<bool> ReadLineAsync(CancellationToken cancellationToken) {
            System.IO.Stream SerialStream;
            System.Byte[] buffer = new Byte[1024];
            System.String data = "";
            System.Int32 results = 0;
            System.String message = "";
            System.UInt32 messagecount = 0;
            List<String> messages = new List<string>();
            System.String Filename = "";

            System.Console.WriteLine("Note: Starting ReadLineAsync!");
            try {
                SerialStream = this.SerialPort.BaseStream;
                while ((cancellationToken.IsCancellationRequested == false) && (this.SerialPort.IsOpen == true)) {
                    results = await SerialStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken);
                    if (results > 0) {
                        data = System.Text.Encoding.ASCII.GetString(buffer, 0, results);

                        System.Console.WriteLine("Bytes received: " + results);
                        System.Console.WriteLine("Data: " + data);

                        foreach (char character in data) {
                            if (character == '\n') {
                                messagecount++;
                                System.Console.WriteLine("Message count: " + messagecount);
                                System.Console.WriteLine("Bytes received: " + message.Length);
                                System.Console.WriteLine("Message: " + message);

                                messages.Add(message.Trim()); // index = count - 1;
                                message = "";
                                if ( messages.Count == 100 ) {
                                    // Note: Weird behavior with OneDrive - need to test further; dumping in root
                                    // if (System.IO.Directory.Exists("Data") == false ) {
                                    //     System.IO.Directory.CreateDirectory("Data");
                                    // }
                                    Filename = System.DateTime.Now.ToString() + ".txt";
                                    Filename = Filename.Replace(":", "_");                                
                                    Filename = Filename.Replace("/", "_");

                                    System.Console.WriteLine(Filename);

                                    System.IO.File.WriteAllLines(Filename, messages.ToArray());

                                    messages.Clear();
                                } else {
                                    // nothing yet...
                                    // need to consider what happens when the "server" shuts down.  Write partial?
                                }

                            } else if (character == '\r') {
                                // do nothing...
                            } else {
                                message += character;
                            }
                        }
                    } else {
                        break;
                    }
                }
                SerialStream.Close();
                // this.SerialPort.Close();
            } catch (Exception ex) {
                System.Console.WriteLine(ex.ToString());
            }

            return (true);
        }

        private void ConnectWithMessage() {
            System.Console.WriteLine("Note: Attempting to connect!");
            this.SerialPort.Open();            
        }

        private void CloseWithMessage() {
            System.Console.WriteLine("Note: Attempting to close!");
            this.SerialPort.Close();
        }

        //private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e) {
        //    SerialPort sp = (SerialPort)sender;
        //    string indata = sp.ReadExisting();
        //    Console.WriteLine("Data Received:");
        //    Console.Write(indata);
        //}

    }

}