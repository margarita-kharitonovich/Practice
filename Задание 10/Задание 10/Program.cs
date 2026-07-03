using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Задание_10.NVI;

namespace Задание_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Паттерн Шаблонный метод
            Console.WriteLine("Паттерн Шаблонный метод:\n");

            Console.WriteLine("Заказ еды:");
            OrderProcessor food = new FoodOrderProcessor();
            food.processOrder();

            Console.WriteLine();

            Console.WriteLine("Заказ техники:");
            OrderProcessor tech = new ElectronicsOrderProcessor();
            tech.processOrder();

            Console.WriteLine();

            // NVI
            Console.WriteLine("Шаблон NVI");

            BankTransferProcessor t1 = new InternalBankTransfer();
            t1.ProcessTransfer();

            Console.WriteLine();

            BankTransferProcessor t2 = new InternationalTransfer();
            t2.ProcessTransfer();
        }
    }
}