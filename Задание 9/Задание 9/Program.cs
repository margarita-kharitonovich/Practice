using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задание 1
            Console.Write("Введите лимит памяти (КБ): ");
            long limit = long.Parse(Console.ReadLine());

            ResourceMonitor monitor = new ResourceMonitor(limit * 1024);
            byte[] data = new byte[700*1024];

            monitor.CheckMemory();

            // Доп задание
            using (BigData big = new BigData(50_000_000))
            {
                Console.WriteLine("Работа с большим объектом...");
            }

            Console.WriteLine("Объект уничтожен.");
        }
    }
}
