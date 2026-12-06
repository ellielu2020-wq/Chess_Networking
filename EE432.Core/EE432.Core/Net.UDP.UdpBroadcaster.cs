using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EE432.Net.UDP {
    public class UdpBroadcaster : System.Net.Sockets.Socket {

        // public IPEndPoint UdpEndPoint;
        public UdpBroadcaster() : base(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp) {
            
        }

        public async Task<bool> BroadcastAsync(IPAddress IPAddress, int port, System.String data, CancellationToken cancellationToken) {
            bool results = false;
            IPEndPoint UdpEndPoint;

            if (IPAddress == null) {
                System.Console.WriteLine("Error: No valid IPAddress was provided!");
            } else if ((port < 0) || (port > 65535)) {
                System.Console.WriteLine("Error: No valid port was provided!");
            } else if ((data == null) || (data.Length == 0)) {
                System.Console.WriteLine("Error: No valid Data was provided!");
            } else {
                System.Console.WriteLine("Note: Attempting to Broadcast!");
                System.Console.WriteLine(IPAddress.ToString());
                UdpEndPoint = new IPEndPoint(IPAddress, port);
                // UdpEndPoint = new IPEndPoint(IPAddress.Parse("192.168.1.255"), port);
                WriteAsync(UdpEndPoint, SocketFlags.Broadcast, data, cancellationToken);
            }

            return (results);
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
                results = await this.SendToAsync(buffer, SocketFlags.None, UdpEndPoint, cancellationToken);                

                //Console.WriteLine("Note: Message sent to " + UdpEndPoint.Address.ToString());
                System.Console.WriteLine("Bytes sent: " + results);
                System.Console.WriteLine("Data: " + data);
            }

            return (results > 0);
        }

        protected override void Dispose(bool disposing) {
            this.Close();

            base.Dispose(disposing);
        }

        public static IPAddress GetBroadCast(IPAddress IPAddress, IPAddress SubnetMask) {
            // https://stackoverflow.com/questions/25281099/how-to-get-the-local-ip-broadcast-address-dynamically-c-sharp
            byte[] BroadcastBytes = new byte[4];
            byte[] IPAddressBytes;
            byte[] SubnetMaskBytes;
            IPAddress Broadcast = null;

            if (IPAddress == null) {
                Console.WriteLine("Error: Invalid IPAddress!");
            } else if (SubnetMask == null) {
                Console.WriteLine("Error: Invalid SubnetMask!");
            } else {
                IPAddressBytes = IPAddress.GetAddressBytes();
                SubnetMaskBytes = SubnetMask.GetAddressBytes();

                System.Console.WriteLine(IPAddress + ": " + BytesToBitString(IPAddressBytes));
                System.Console.WriteLine(SubnetMask + ": " + BytesToBitString(SubnetMaskBytes));

                for (int i = 0; i < 4; i++) {
                    BroadcastBytes[i] = (byte)(IPAddressBytes[i] | (byte)~SubnetMaskBytes[i]);
                }                

                Broadcast = new IPAddress(BroadcastBytes);
                System.Console.WriteLine(Broadcast + ": " + BytesToBitString(BroadcastBytes));
            }

            return (Broadcast);
        }

        private static String BytesToBitString(byte[] Bytes) {
            String results = "";
            System.Collections.BitArray Bits;

            Bits = new System.Collections.BitArray(Bytes);
            for (int Byte_index = 0; Byte_index < Bytes.Length; Byte_index++ ) {
                for (int Bit_index = 7; Bit_index >= 0; Bit_index-- ) {
                    if (Bits[(8*Byte_index) + Bit_index] == true) {
                        results += "1";
                    } else {
                        results += "0";
                    }
                }
                if (Byte_index < (Bytes.Length-1)) {
                    results += ".";
                }
            }
            return (results);
        }
    }
}
