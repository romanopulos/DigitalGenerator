using DigitalGenerator;
using ServiceLib;
using System.Configuration;

namespace DigitalQuatationReceiver
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string labelMine = ConfigurationManager.AppSettings["RomanY"];
            Console.WriteLine(labelMine);
            Task[] tasks = new Task[3];
            ReciverMulticastInitials reciver = new ReciverMulticastInitials();
            StatisticsIndexes stat = new StatisticsIndexes();
            tasks[0] = reciver.UdpMulticastOperate(reciver.Cancel_Token);
            tasks[1] = stat.CalculateStatistics(stat.Cancel_Token);
            tasks[2] = KeyReader.SetKeyReader();
            await Task.WhenAll(tasks).WaitAsync(reciver.Cancel_Token);
        }
    }
}
