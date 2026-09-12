using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_10
{
    public class FoodOrderProcessor : OrderProcessor
    {
        protected override bool needPreparation()
        {
            return true;
        }

        protected override void prepareOrder()
        {
            Console.WriteLine("Приготовление еды.");
        }

        protected override void calculatePrice()
        {
            Console.WriteLine("Расчёт стоимости еды.");
        }

        protected override void sendNotification()
        {
            Console.WriteLine("SMS: заказ еды готов.");
        }
    }
}
