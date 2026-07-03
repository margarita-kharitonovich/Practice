using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_10.NVI
{
    public class InternationalTransfer : BankTransferProcessor
    {
        protected override decimal CalculateFee()
        {
            return 15m;
        }

        protected override void ExecuteTransfer()
        {
            Console.WriteLine("Международный SWIFT перевод выполнен");
        }

        protected override void SendReceipt()
        {
            Console.WriteLine("Чек отправлен через SMS + Email");
        }
    }
}
