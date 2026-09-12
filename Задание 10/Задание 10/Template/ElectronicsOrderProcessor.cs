using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_10
{
    public class ElectronicsOrderProcessor : OrderProcessor
    {
        protected override bool needWarranty()
        {
            return true;
        }

        protected override void warrantyService()
        {
            Console.WriteLine("Оформление гарантии.");
        }

        protected override void calculatePrice()
        {
            Console.WriteLine("Расчёт стоимости техники.");
        }

        protected override void sendNotification()
        {
            Console.WriteLine("Email: заказ техники оформлен.");
        }
    }
}
