using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_work_adp_8.Task2
{
    public class ExternalPaymentSystemB
    {
        public void SendPayment(double amount)
            => Console.WriteLine($"[Система B] Отправка: {amount} ₸");

        public void ProcessRefund(double amount)
            => Console.WriteLine($"[Система B] Обработка возврата: {amount} ₸");
    }
}
