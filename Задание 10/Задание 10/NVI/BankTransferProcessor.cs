using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_10.NVI
{
    public abstract class BankTransferProcessor
    {
        // NVI — алгоритм перевода
        public void ProcessTransfer()
        {
            ValidateRequest();

            decimal fee = CalculateFee();

            WithdrawMoney(fee);

            ExecuteTransfer();

            SendReceipt();

            LogOperation();
        }

        private void ValidateRequest()
        {
            Console.WriteLine("Проверка данных перевода...");
        }

        private void WithdrawMoney(decimal fee)
        {
            Console.WriteLine($"Списание комиссии: {fee} EUR");
        }

        private void LogOperation()
        {
            Console.WriteLine("Лог операции сохранён");
        }

        protected abstract decimal CalculateFee();

        protected abstract void ExecuteTransfer();

        protected virtual void SendReceipt()
        {
            Console.WriteLine("Чек отправлен на email по умолчанию");
        }
    }
}
