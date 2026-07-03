using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace AdditionalTask
{
    class Program
    {
        private static int counter = 0;
        private static object lockObject = new object();

        static async Task Main(string[] args)
        {
            Console.WriteLine("Запуск трех потоков с поочередным выполнением:");

            await RunThreadAsync("Поток 1");
            await RunThreadAsync("Поток 2");
            await RunThreadAsync("Поток 3");

            Console.WriteLine("Все потоки завершили работу");
            Console.WriteLine($"Итоговое значение счетчика: {counter}");
        }

        static async Task RunThreadAsync(string threadName)
        {
            await Task.Run(() =>
            {
                for (int i = 0; i < 10; i++)
                {
                    lock (lockObject)
                    {
                        counter++;
                        Console.WriteLine($"{threadName}: {counter}");
                    }
                }
            });
        }
    }
}
