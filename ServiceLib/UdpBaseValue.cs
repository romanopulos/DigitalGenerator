using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLib
{
    public enum OperationUdp
    {
        Send = 1,
        Receive = 2
    }
    public class UdpBaseValue
    {
        public UdpClient udpClientSender { get; set; }
        public UdpClient udpClientReceiver { get; set; }
        public UdpClient udpClient { get; set; }
        public IPAddress groupAddress { get; set; }
        public long interfaceIndex { get; set; }

        public UnicodeEncoding unicEncoding { get; set; }
        public IPEndPoint endPoint { get; set; }

    }
}
