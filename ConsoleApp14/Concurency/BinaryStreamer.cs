using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14.Concurency
{
    public static class BinaryStreamer
    {
        public static Task RunAsync() => SemaphoreSlimDemo();

        static async Task SemaphoreSlimDemo()
        {
            var cts = new CancellationTokenSource();
            Console.WriteLine("SemaphoreSlim demo. Press ENTER to stop…");

            var gate = new SemaphoreSlim(1, 1);

            var printer = Task.Run(async () =>
            {
                int bit = 1;
                while (!cts.IsCancellationRequested)
                {
                    await gate.WaitAsync(cts.Token);
                    gate.Release();

                    var prev = Console.ForegroundColor;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(bit);
                    Console.ForegroundColor = prev;

                    bit ^= 1;
                    await Task.Yield();
                }
            }, cts.Token);

            var pauser = Task.Run(async () =>
            {
                while (!cts.IsCancellationRequested)
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), cts.Token);
                    await gate.WaitAsync(cts.Token);

                    var prev = Console.ForegroundColor;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine();
                    Console.WriteLine("Neo, you are the chosen one");
                    Console.ForegroundColor = prev;

                    await Task.Delay(TimeSpan.FromSeconds(5), cts.Token);
                    Console.WriteLine();
                    gate.Release();
                }
            }, cts.Token);

            _ = Task.Run(() => Console.ReadLine()).ContinueWith(_ => cts.Cancel());

            try { await Task.WhenAll(printer, pauser); } catch { }
        }
    }
}
