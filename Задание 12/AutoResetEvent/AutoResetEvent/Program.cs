using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace Задание_11_1
{
    internal class Program
    {
        static AutoResetEvent autoEvent = new AutoResetEvent(false);

        static void Worker()
        {
            Console.WriteLine("Рабочий поток выполняет работу...");
            Thread.Sleep(3000);

            Console.WriteLine("Рабочий поток подал сигнал.");
            autoEvent.Set();
            autoEvent.Set();
        }

        static void Waiting()
        {
            Console.WriteLine($"Поток {Thread.CurrentThread.ManagedThreadId} ожидает...");

            autoEvent.WaitOne();

            Console.WriteLine($"Поток {Thread.CurrentThread.ManagedThreadId} продолжил работу.");
        }

        static void Main(string[] args)
        {
            Thread worker = new Thread(Worker);

            Thread t1 = new Thread(Waiting);
            Thread t2 = new Thread(Waiting);

            t1.Start();
            t2.Start();

            worker.Start();

            worker.Join();
            t1.Join();
            t2.Join();
        }
    }
}
