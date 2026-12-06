using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace EE432.Net.ICMP {
    public class ICMPManager {

        // private System.Collections.Concurrent.ConcurrentBag<> ConcurrentBag;

        public ICMPManager() {

        }

        public static IPStatus Send(IPAddress Destination) {
            PingReply PingReply = null;
            String Output = "";

            return (Send(Destination, ref PingReply, ref Output));
        }

        public static IPStatus Send(IPAddress Destination, ref String Output) {
            PingReply PingReply = null;

            return (Send(Destination, ref PingReply, ref Output));
        }

        public static IPStatus Send(IPAddress Destination, ref PingReply PingReply, ref String Output) {
            Ping PingSender = new Ping();
            PingOptions Options = new PingOptions();
            IPStatus IPStatus;
            string Data = "ABCDEFGHIJKLMNOPQRSTUVWXYZ123456";
            byte[] Buffer = Encoding.ASCII.GetBytes(Data);
            int Timeout = 120;

            // Format from EE432 "Ping Scanner" Assignment 
            // IPAddress,IPStatus,DateTime
            Options.DontFragment = true;
            // Options.Ttl = 0; // Default = 128

            try {
                Output = "";
                PingReply = PingSender.Send(Destination, Timeout, Buffer, Options);
                IPStatus = PingReply.Status;
                Output = Destination.ToString() + "," + IPStatus.ToString() + "," + DateTime.Now.ToString();
            } catch (Exception ex) {
                IPStatus = IPStatus.Unknown;
                Output = Destination.ToString() + "," + IPStatus.ToString() + "," + DateTime.Now.ToString();
            }

            return (IPStatus);
        }

    }

    public delegate void ICMPEvent(String Destination, ICMPEventArgs e);

    public class ICMPEventArgs : System.EventArgs {

        public System.String metadata;
        public System.String data;

        public ICMPEventArgs(System.String metadata, System.String data) {
            this.metadata = metadata;
            this.data = data;
        }
    }
}
