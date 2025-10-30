using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_work_adp_8.Task2
{
    public class ExternalPaymentSystemA
    {
        public void MakePayment(double amount)
            => Console.WriteLine($"[Система A] Платёж: {amount} ₸");

        public void MakeRefund(double amount)
            => Console.WriteLine($"[Система A] Возврат: {amount} ₸");
    }
}
