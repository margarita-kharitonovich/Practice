using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_9
{
    public class ResourceMonitor
    {
        private long memoryLimit;

        public ResourceMonitor(long memoryLimit)
        {
            this.memoryLimit = memoryLimit;
        }

        public void CheckMemory()
        {
            long currentMemory = GC.GetTotalMemory(false);

            Console.WriteLine($"Используется памяти: {currentMemory / 1024} КБ");

            if (currentMemory >= memoryLimit)
            {
                Console.WriteLine("Превышен допустимый лимит памяти!");
            }
            else if (currentMemory >= memoryLimit * 0.8)
            {
                Console.WriteLine("Внимание! Использование памяти приближается к лимиту.");
            }
            else
            {
                Console.WriteLine("Использование памяти в норме.");
            }
        }
    }
}
