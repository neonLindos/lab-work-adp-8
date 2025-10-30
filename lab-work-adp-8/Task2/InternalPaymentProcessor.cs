using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_work_adp_8.Task2
{
    public class InternalPaymentProcessor : IPaymentProcessor
    {
        public void ProcessPayment(double amount)
            => Console.WriteLine($"[Внутренняя] Оплата: {amount} ₸");

        public void RefundPayment(double amount)
            => Console.WriteLine($"[Внутренняя] Возврат: {amount} ₸");
    }
}
