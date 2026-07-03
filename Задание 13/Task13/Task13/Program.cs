using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Remoting.Messaging;
using System.Threading;

namespace Task13
{
    delegate string TextDelegate(string text);

    internal class Program
    {
        static string ProcessText(string text)
        {
            Console.WriteLine($"Обработка текста в потоке {Thread.CurrentThread.ManagedThreadId}");

            Thread.Sleep(3000);

            return text.ToUpper();
        }

        static void Callback(IAsyncResult ar)
        {
            Console.WriteLine("Callback вызван.");

            AsyncResult result = (AsyncResult)ar;
            TextDelegate del = (TextDelegate)result.AsyncDelegate;

            string processedText = del.EndInvoke(ar);

            Console.WriteLine($"Результат: {processedText}");

            Console.WriteLine($"Состояние: {ar.AsyncState}");
        }

        static void Main(string[] args) {
            TextDelegate del = ProcessText;

            Console.WriteLine($"Главный поток: {Thread.CurrentThread.ManagedThreadId}");

            del.BeginInvoke("Привет, мир!", Callback, "Асинхронная обработка текста");

            Console.WriteLine("Главный поток продолжает работать...");

            Console.ReadLine();
        }
    }
}
