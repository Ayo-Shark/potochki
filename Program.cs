using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        static string Fit(string text, int width)
        {
            if (text.Length <= width)
                return text;

            return text.Substring(0, width - 3) + "...";
        }


        var urls = new List<string>
        {
           
          
            "https://github.com/Ayo-Shark/Process",
            "https://hsr.hoyoverse.com/gift",
            "https://disk.360.yandex.ru/i/1jfZNFK_nw8yfg",
            "https://challenge.braim.org/signup"
        };

        Console.WriteLine($"{"URL",-35} {"Прогресс",-10} {"Потоки",-10}");
        Console.WriteLine(new string('-', 60));

       
        var cts = new CancellationTokenSource();

        Console.WriteLine("Нажмите любую клавишу для отмены...\n");

        _ = Task.Run(() =>
        {
            Console.ReadKey();
            cts.Cancel();
        });

        var tasks = new List<Task<int>>();

        foreach (var url in urls)
        {
            var progress = new Progress<int>(p =>
            {
                Console.WriteLine($"{Fit(url, 35),-35} {p + "%",-10} {Thread.CurrentThread.ManagedThreadId,-10}");
            });

            tasks.Add(DownlPageAsync(url, cts.Token, progress));
        }

        try
        {
            int[] results = await Task.WhenAll(tasks);

            int tot = 0;

            foreach (var r in results)
                tot += r;

            Console.WriteLine($"\nОбщее количество символов: {tot}");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("\nОперация была отменена.");
        }
    }

    static async Task<int> DownlPageAsync(string url, CancellationToken token, IProgress<int> progress)
    {
        static string Fit(string text, int width)
        {
            if (text.Length <= width)
                return text;

            return text.Substring(0, width - 3) + "...";
        }
        Console.WriteLine($"Запуск {Fit(url, 35),-35} | {Thread.CurrentThread.ManagedThreadId}");
        Console.WriteLine(new string('-', 60));

        using var client = new HttpClient();

        for (int i = 1; i <= 5; i++)
        {
            token.ThrowIfCancellationRequested();

            await Task.Delay(300, token);

            progress.Report(i * 20);
        }

        string content = await client.GetStringAsync(url, token);
        Console.WriteLine(new string('-', 60));
        Console.WriteLine($"Конец  {Fit(url, 35),-35} | {Thread.CurrentThread.ManagedThreadId}");

        return content.Length;
    }
}