using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ServiceLib
{
    public struct QuatationRange
    {
        [XmlAttribute("MinQ")]
        public string MinQ;
        [XmlAttribute("MaxQ")]
        public string MaxQ;
        public QuatationRange(string minQ, string maxQ)
        {
            MinQ = minQ;    
            MaxQ = maxQ;                
        }
    }
    [XmlRoot("UdpSettings")]
    public class UdpSettings
    {
        [XmlElement("Quotationrange")]
        public QuatationRange Range { get; set; }
        [XmlElement("MulticastGroupAddress")]
        public required string MulticastGroupAddress { get; set; }
        [XmlElement("RemotePort")]
        public required int RemotePort { get; set; }
        [XmlArray("UdpMulticastList")]
        [XmlArrayItem("UdpReceiver")]
        public UdpReceiver[] UdpMulticastList;
    }
}
