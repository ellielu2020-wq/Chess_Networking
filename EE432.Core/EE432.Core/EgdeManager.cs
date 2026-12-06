using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace EE432.NetworkDemo {
    internal class EgdeManager {
    }

    internal interface EdgeAssignment {

        public Boolean ImportAssignment(String Filename, out System.Collections.Generic.List<double> values);
        public Boolean Push(System.Net.Sockets.TcpClient CurrentClient, int AssignmentEnum, int AssignmentArgCount, System.Collections.Generic.List<double> values);



    }

    internal class MacLaurin : EdgeAssignment {
        public bool Push(TcpClient CurrentClient, int AssignmentEnum, int AssignmentArgCount, List<double> values) {
            throw new NotImplementedException();
        }
    }
}
