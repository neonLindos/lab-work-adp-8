using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_work_adp_8.Task2
{
    public class PaymentAdapterA : IPaymentProcessor
    {
        private readonly ExternalPaymentSystemA _system;

        public PaymentAdapterA(ExternalPaymentSystemA system) => _system = system;

        public void ProcessPayment(double amount) => _system.MakePayment(amount);
        public void RefundPayment(double amount) => _system.MakeRefund(amount);
    }
}
