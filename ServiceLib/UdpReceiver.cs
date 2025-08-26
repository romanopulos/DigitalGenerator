using System.Xml.Serialization;

namespace ServiceLib
{
    public class UdpReceiver
    {
        [XmlAttribute("IpAdress")]
        public string IpAdress { get; set; }
        [XmlAttribute("Port")]
        public string Port { get; set; }
    }
}
