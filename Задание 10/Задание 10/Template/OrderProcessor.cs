using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_10
{
    public abstract class OrderProcessor
    {
        public void processOrder()
        {

            checkOrder();

            if (needPreparation())
            {
                prepareOrder();
            }

            calculatePrice();
            payOrder();

            if (needWarranty())
            {
                warrantyService();
            }

            sendNotification();
        }

        private void checkOrder()
        {
            Console.WriteLine("Проверка заказа.");
        }

        protected abstract void calculatePrice();

        private void payOrder()
        {
            Console.WriteLine("Оплата заказа.");
        }

        protected abstract void sendNotification();

        protected bool needPreparation()
        {
            return false;
        }

        protected void prepareOrder()
        {
        }

        protected bool needWarranty()
        {
            return false;
        }

        protected void warrantyService()
        {
        }
    }
}
