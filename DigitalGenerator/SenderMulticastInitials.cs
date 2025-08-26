using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
using ServiceLib;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.VisualBasic;
using System.Diagnostics;


namespace DigitalGenerator
{
    public  class SenderMulticastInitials : MulticastInitials
    {
        public override async Task UdpMulticastOperate(CancellationToken cancellationToken)
        {            
            var settings = GetInitials();
            var udpBaseValue = await GetUdpBaseValues(settings, OperationUdp.Send);            
            await Semaphore.WaitAsync(Cancel_Token);
            try
            {
                StatisticsIndexes.SendStorage = new BulkCollection<decimal>(1_100_000_000_000);
                UdpSendEngine = udpBaseValue.udpClient;
                UdpSendEngine.JoinMulticastGroup((int)udpBaseValue.interfaceIndex, udpBaseValue.groupAddress);
                TaskFactory taskFactory = new TaskFactory(cancellationToken);
                await taskFactory.StartNew(async () =>
                {
                    while (true)
                    {
                        decimal minVal = System.Convert.ToDecimal(settings.Range.MinQ);
                        decimal maxVal = System.Convert.ToDecimal(settings.Range.MaxQ);
                        decimal randomNumber = Decimal.Round(GetRandomDecimal(minVal, maxVal),2);
                        if (KeyReader.KeyResult == Keys.Cancelation)
                        {
                            Source.Cancel();
                        }
                        if (cancellationToken.IsCancellationRequested)
                        {
                            break;
                        }
                        Console.WriteLine($"Current quatation is {randomNumber}");
                        StatisticsIndexes.SendStorage[StatisticsIndexes.SendStorage.Count - 1] = randomNumber;
                        byte[] data = udpBaseValue.unicEncoding.GetBytes(randomNumber.ToString()
                            + ";" + StatisticsIndexes.SendStorage.Count.ToString());                        
                        
                        await UdpSendEngine.SendAsync(data, data.Length, udpBaseValue.endPoint);
                        StatisticsIndexes.QuatationTotalCountSent++;
                    }
                });
            }
            catch (SocketException ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
            catch (OutOfMemoryException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                UdpSendEngine?.DropMulticastGroup(udpBaseValue.groupAddress);
                UdpSendEngine?.Close();
                Source?.Dispose();
                Semaphore?.Release();
                GC.Collect(); 
            }

        }
        
    }
}
