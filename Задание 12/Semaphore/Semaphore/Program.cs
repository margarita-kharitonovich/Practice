using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Threading;

namespace AdditionalTask
{
    internal class Program
    {
        static Semaphore semaphore = new Semaphore(2, 2);

        static object locker = new object();

        static void Work()
        {
            semaphore.WaitOne();

            try
            {
                string message = $"Поток {Thread.CurrentThread.ManagedThreadId} получил доступ";

                Console.WriteLine(message);

                lock (locker)
                {
                    File.AppendAllText("info.log", message + "\n");
                }

                Thread.Sleep(2000);
            }
            finally
            {
                semaphore.Release();
            }
        }

        static void Main(string[] args)
        {
            Thread[] threads = new Thread[5];

            for (int i = 0; i < threads.Length; i++)
            {
                threads[i] = new Thread(Work);
                threads[i].Start();
            }

            foreach (Thread t in threads)
            {
                t.Join();
            }

            Console.WriteLine("Работа завершена.");
        }
    }
}
