using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace Application
{
    class Program
    {
        static void Main()
        {
            bool createdNew;

            Mutex mutex = new Mutex(true, "MyProgramMutex", out createdNew);

            if (!createdNew)
            {
                Console.WriteLine("Программа уже запущена.");
                return;
            }

            Console.WriteLine("Программа работает.");
            Console.ReadLine();

            mutex.ReleaseMutex();
        }
    }
}
