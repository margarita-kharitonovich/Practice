using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_10.NVI
{
    public class InternalBankTransfer : BankTransferProcessor
    {
        protected override decimal CalculateFee()
        {
            return 0.5m;
        }

        protected override void ExecuteTransfer()
        {
            Console.WriteLine("Перевод внутри одного банка выполнен");
        }
    }
}
