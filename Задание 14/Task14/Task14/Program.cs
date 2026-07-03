using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Task14
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine($"[Main] Старт. Поток ID: {Environment.CurrentManagedThreadId}");

            Task parallelTask = Task.Run(() =>
            {
                Parallel.Invoke(
                    () => MethodOne(),
                    () => MethodTwo()
                );
            });

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"[Main] Работает параллельно... Поток ID: {Environment.CurrentManagedThreadId}");
                await Task.Delay(300);
            }

            Console.WriteLine("[Main] Ожидаем завершения параллельных задач...");

            await parallelTask;

            Console.WriteLine("[Main] Все задачи завершили работу.");

            // Дополнительное задание
            int size = 1_500_000;
            int[] numbers = new int[size];

            Random rnd = new Random();
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = rnd.Next(1, 10_000);
            }

            Console.WriteLine($"\nМассив из {size:N0} элементов успешно создан.");
            Console.WriteLine("Выполняем параллельный PLINQ-запрос...\n");

            var oddNumbers = numbers.AsParallel()
                                    .Where(n => n % 2 != 0)
                                    .ToArray();

            Console.WriteLine($"Найдено нечетных чисел: {oddNumbers.Length:N0}");

            Console.WriteLine("Первые 10 нечетных чисел из результата:");
            for (int i = 0; i < Math.Min(10, oddNumbers.Length); i++)
            {
                Console.Write(oddNumbers[i] + " ");
            }
            Console.WriteLine();

            Console.WriteLine("[Main] Все задачи и основной поток завершили работу.");
        }

        static void MethodOne()
        {
            Console.WriteLine($"[Метод 1] Начат. Поток ID: {Environment.CurrentManagedThreadId}");
            Thread.Sleep(1500);
            Console.WriteLine($"[Метод 1] Завершен. Поток ID: {Environment.CurrentManagedThreadId}");
        }

        static void MethodTwo()
        {
            Console.WriteLine($"[Метод 2] Начат. Поток ID: {Environment.CurrentManagedThreadId}");
            Thread.Sleep(1000);
            Console.WriteLine($"[Метод 2] Завершен. Поток ID: {Environment.CurrentManagedThreadId}");
        }
    }
}
