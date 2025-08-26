using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLib
{
    public class StatisticsIndexes
    {
        public CancellationTokenSource Source = new CancellationTokenSource();
        public CancellationToken Cancel_Token => Source.Token;
        public static readonly SemaphoreSlim Semaphore = new SemaphoreSlim(1);
        public static ulong QuatationTotalCountSent { get; set; }
        public static List<decimal> ValueListGeneral { get; set; }
        public static List<decimal> ValueListReceived { get; set; }
        public static BulkCollection<decimal> SendStorage { get; set; }
        public static BulkCollection<decimal> ReceivedStorage { get; set; }
        public static double ReceivePercent { get; set; }
        public static double AverageArithmeticValue { get; set; }
        public static double StandardDeviationValue { get; set; }
        public static double ModeValue { get; set; }
        public static double MedianaValue { get; set; }
        public Dictionary<decimal, int> StatStorage { get; set; }

        public async ValueTask<long> GetAverage(BulkCollection<decimal> quatations)
        {
            if (quatations == null || !quatations.Any())
            {
                throw new ArgumentException("Source can't be empty!!");
            }
            var tempList = quatations;
            return await Task.Run(() => (long)tempList.Sum(x => x)/ tempList.Count());
            
        }

        public async ValueTask<double> GetStandardDeviation(BulkCollection<decimal> quatations)
        {
            if (quatations == null || !quatations.Any())
            {
                throw new ArgumentException("Source can't be empty!!");
            }
            var tempList = quatations;
            var average = await GetAverage(tempList).ConfigureAwait(true);
            var sumOfSquareDifferences = (long)tempList.Sum(x => (x - average) *
                (x - average));
            long numb = tempList.Count();
            if (numb <= 1)
            {
                return 0;                
            }
            return Math.Sqrt(sumOfSquareDifferences / numb - 1);
        }

        public async ValueTask<long> GetModa(BulkCollection<decimal> quatations)
        {
            if (quatations == null || !quatations.Any())
            {
                throw new ArgumentException("Source can't be empty!!");
            }
            var tempList = quatations;
            var moda = await Task.Run(() => tempList.GroupBy(res => (long)res).
                OrderByDescending(serial => serial.Count()).First().Key);
            return moda;
        }

        public async ValueTask<long> GetMediana(BulkCollection<decimal> quatations)
        {
            if (quatations == null || !quatations.Any())
            {
                throw new ArgumentException("Source can't be empty!!");
            }
            var tempList = quatations;
            var midindex = await Task.Run(() => tempList.OrderBy(x => x)?.Count() ?? 0/2);
            if (midindex != 0)
            {
                return (int)tempList.ElementAt(midindex);
            }
            else
            {
                return (int)(tempList.ElementAt(midindex) + tempList.ElementAt(midindex) / 2);
            }
        }

        public async Task CancelChecker(CancellationToken cancellationToken)
        {
            if (!cancellationToken.IsCancellationRequested)
            {
                if (KeyReader.KeyResult == Keys.Cancelation)
                {
                    Source.Cancel();
                }
            }
        }
        public async Task CalculateStatistics(CancellationToken cancellationToken)
        {
            try
            {
                while (true)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        break;
                    }
                    Task[] tasks = new Task[5];
                    tasks[0] = Task.Factory.StartNew(async () => AverageArithmeticValue = await GetAverage(ReceivedStorage));
                    tasks[1] = Task.Factory.StartNew(async () => StandardDeviationValue = await GetStandardDeviation(ReceivedStorage));
                    tasks[2] = Task.Factory.StartNew(async () => ModeValue = await GetModa(ReceivedStorage));
                    tasks[3] = Task.Factory.StartNew(async () => MedianaValue = await GetMediana(ReceivedStorage));
                    tasks[4] = Task.Factory.StartNew(async () => await CancelChecker(cancellationToken));
                    await Task.Factory.ContinueWhenAll(tasks, completedTasks =>
                    {
                        Console.WriteLine("Calculations done.");
                        if (KeyReader.KeyResult == Keys.Cancelation)
                        {
                            Source.Cancel();
                        }
                    });
                }
            }
            catch(TaskCanceledException ex)
            {
                Console.WriteLine(ex.Source?.ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Source?.ToString());
            }
            finally
            {
                Source?.Dispose();
                GC.Collect();
            }
            Console.WriteLine("Check Point for calculations");
        }
    }
}
