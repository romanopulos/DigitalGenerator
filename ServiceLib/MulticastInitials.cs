using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Xml;
using System.Runtime;
using Microsoft.VisualBasic;

namespace ServiceLib
{
    public abstract class MulticastInitials
    {
        public CancellationTokenSource Source = new CancellationTokenSource();
        public CancellationToken Cancel_Token => Source.Token;
        public static readonly SemaphoreSlim Semaphore = new SemaphoreSlim(1);
        public static readonly SemaphoreSlim SemaphoreReceive = new SemaphoreSlim(1);
        public static Random RndValue = new Random();
        public static UdpClient UdpSendEngine { get; set; }
        public static UdpClient UdpReceiveEngine { get; set; }
        public static IPAddress IpConnectListener { get; set; }
        public static IPEndPoint IpEnPListener { get; set; }
        public static UnicodeEncoding UnicodeEncoding { get; set; }
        public static string FilePath
        {
            get
            {
                return Path.Combine(Environment.CurrentDirectory, "GeneratorSettings.xml");
            }
        }

        protected UdpSettings GetInitials()
        {
            UdpSettings xmlSettings = new()
            {
                MulticastGroupAddress = String.Empty,
                RemotePort = 0
            };
            XmlSerializer serializer = new XmlSerializer(typeof(UdpSettings));
            try
            {
                using (StreamReader reader = new StreamReader(FilePath))
                {
                    xmlSettings = (UdpSettings)serializer.Deserialize(reader);
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Invalid XML format: {ex.Message}");
            }
            catch (XmlException ex)
            {
                Console.WriteLine($"XML Parsing Error at line {ex.LineNumber}: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General error: {ex.Message}");
            }
            return xmlSettings;
        }
        protected decimal GetRandomDecimal(decimal minValue, decimal maxValue)
        {
            // Create a new Random object (or reuse an existing one for better randomness over time)
            Random random = new Random();

            // Generate a random double between 0.0 and 1.0
            double randomDouble = random.NextDouble();

            // Scale the random double to the desired decimal range
            decimal range = maxValue - minValue;
            decimal randomDecimal = (decimal)randomDouble * range + minValue;

            return randomDecimal;
        }
        protected async Task<UdpBaseValue> GetUdpBaseValues(UdpSettings settings, OperationUdp operation)
        {
            var listener = IPAddress.Parse(settings.UdpMulticastList[0].IpAdress);
            var ipEnPListener = new IPEndPoint(listener, int.Parse(settings.UdpMulticastList[0].Port));
            IPv6MulticastOption ipv6MulticastOption = new IPv6MulticastOption(listener);
            IPAddress group = ipv6MulticastOption.Group;
            long interfaceIndex = ipv6MulticastOption.InterfaceIndex;
            IPv6MulticastOption ipv6MulticastOption2 = new IPv6MulticastOption(group, interfaceIndex);
            group = ipv6MulticastOption2.Group;
            var index = ipv6MulticastOption2.InterfaceIndex;
            return await Task.Factory.StartNew(() => 
                    new UdpBaseValue
                    {
                        groupAddress = group,
                        udpClient = operation == OperationUdp.Send ? new UdpClient(AddressFamily.InterNetworkV6) :
                        new UdpClient(ipEnPListener.Port, AddressFamily.InterNetworkV6),
                        interfaceIndex = index,
                        endPoint = ipEnPListener,
                        unicEncoding = new UnicodeEncoding()
                    }
                );
        }

        public abstract Task UdpMulticastOperate(CancellationToken cancellationToken);

    }
}
