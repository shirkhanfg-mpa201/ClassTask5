using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentSystem
{
    public class CashPayment : IPayment
    {
        public string GetPaymentInfo()
        {
            return "Nagd odenildi";
        }

        public void Pay(double amount)
        {
            Console.WriteLine($"{amount} nagd odenildi");
        }
    }
}
