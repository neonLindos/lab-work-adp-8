using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_work_adp_8.Task2
{
    public class PaymentAdapterB : IPaymentProcessor
    {
        private readonly ExternalPaymentSystemB _system;

        public PaymentAdapterB(ExternalPaymentSystemB system) => _system = system;

        public void ProcessPayment(double amount) => _system.SendPayment(amount);
        public void RefundPayment(double amount) => _system.ProcessRefund(amount);
    }
}
