using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Threading;

namespace Задание_11
{
    internal class Program
    {
        static object locker = new object();

        static string resultFile = "result.txt";

        static int counter = 0;

        static void ReadandWrite(object fileNameObj)
        {
            string fileName = (string)fileNameObj;

            string text = File.ReadAllText(fileName);

            lock (locker)
            {
                File.AppendAllText(resultFile, $"Данные из {fileName}:\n");
                File.AppendAllText(resultFile, text + "\n\n");

                Console.WriteLine($"Файл {fileName} обработан.");
            }
        }

        static void Count()
        {
            for (int i = 0; i < 10; i++)
            {
                lock (locker)
                {
                    counter++;
                    Console.WriteLine($"Поток {Thread.CurrentThread.ManagedThreadId}: {counter}");
                }

                Thread.Sleep(100);
            }
        }

        static void Main(string[] args)
        {
            // Задание 1

            File.WriteAllText(resultFile, "");

            Thread thread1 = new Thread(new ParameterizedThreadStart(ReadandWrite));
            Thread thread2 = new Thread(new ParameterizedThreadStart(ReadandWrite));

            thread1.Start("file1.txt");
            thread2.Start("file2.txt");

            thread1.Join();
            thread2.Join();

            Console.WriteLine("Работа завершена.");

            // Дополнительное задание

            Console.WriteLine("\nДополнительное задание:");

            Thread t1 = new Thread(Count);
            Thread t2 = new Thread(Count);
            Thread t3 = new Thread(Count);

            t1.Start();
            t1.Join();

            t2.Start();
            t2.Join();

            t3.Start();
            t3.Join();
        }
    }
}
