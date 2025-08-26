using ServiceLib;
using System.Configuration;
using System.Threading.Tasks;

namespace DigitalGenerator
{
    internal class Program
    {
        static void  Main(string[] args)
        {
            string pathValue = Environment.GetEnvironmentVariable("gcAllowVeryLargeObjects");
            string labelMine = ConfigurationManager.AppSettings["RomanY"];
            Console.WriteLine(labelMine);
            Task[] tasks = new Task[2];
            SenderMulticastInitials Stat = new SenderMulticastInitials();
            tasks[0] = Stat.UdpMulticastOperate(Stat.Cancel_Token);
            tasks[1] = KeyReader.SetKeyReader();
            Task.WhenAll(tasks).Wait();
        }
    }
}
