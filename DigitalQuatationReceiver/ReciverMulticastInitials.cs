using ServiceLib;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Reflection.PortableExecutable;

namespace DigitalQuatationReceiver
{
    public class ReciverMulticastInitials : MulticastInitials
    {
        public override async Task UdpMulticastOperate(CancellationToken cancellationToken)
        {
            var settings = GetInitials();
            var udpBaseValue = await GetUdpBaseValues(settings, OperationUdp.Receive);
            await SemaphoreReceive.WaitAsync(Cancel_Token);
            try
            {
                StatisticsIndexes.ReceivedStorage = new BulkCollection<decimal>(1_100_000_000_000);
                UdpReceiveEngine = udpBaseValue.udpClient;
                UdpReceiveEngine.JoinMulticastGroup(udpBaseValue.groupAddress);
                TaskFactory taskFactory = new TaskFactory(cancellationToken);
                await taskFactory.StartNew(async () =>
                {
                    long totalListSentLength = 0;
                    while (true)
                    {
                        if (cancellationToken.IsCancellationRequested)
                        {
                            break;
                        }
                        if (KeyReader.KeyResult == Keys.Cancelation)
                        {
                            Source.Cancel();
                        }
                        if (KeyReader.KeyResult == Keys.Printing)
                        {                            
                            var lostQuatationCount = totalListSentLength -
                                StatisticsIndexes.ReceivedStorage.Count;
                            Console.WriteLine("===============================================");
                            Console.WriteLine($"Average arithmetic value is {StatisticsIndexes.AverageArithmeticValue}");
                            Console.WriteLine($"Standard deviation value is {StatisticsIndexes.StandardDeviationValue}");
                            Console.WriteLine($"Mode value is {StatisticsIndexes.ModeValue}");
                            Console.WriteLine($"Mediana value is {StatisticsIndexes.MedianaValue}");
                            Console.WriteLine($"Quatations lost is {lostQuatationCount}");
                            Console.WriteLine("===============================================");
                        }
                        IPEndPoint endpoint = new IPEndPoint(IPAddress.IPv6Any, 50);
                        if (UdpReceiveEngine.Available > 0)
                        {
                            var receiveResult = await UdpReceiveEngine.ReceiveAsync();
                            var obtainedValue = udpBaseValue.unicEncoding.GetString(receiveResult.Buffer).Split(";");                            
                            if (obtainedValue.Length > 0 && long.TryParse(obtainedValue[1], out long arLength)
                                && decimal.TryParse(obtainedValue[0], out decimal resultQuatation))
                            {
                                totalListSentLength = arLength;
                                StatisticsIndexes.ReceivedStorage[StatisticsIndexes.ReceivedStorage.Count - 1] = resultQuatation;
                            }
                        }
                    }
                });
            }
            catch (SocketException ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                UdpReceiveEngine?.DropMulticastGroup(udpBaseValue.groupAddress);
                UdpReceiveEngine?.Close();
                Source?.Dispose();
                SemaphoreReceive?.Release();
                GC.Collect();
            }
        }

    }
}
