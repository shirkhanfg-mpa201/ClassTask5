using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentSystem
{
    internal class CardPayment : IPayment
    {
        public string GetPaymentInfo()
        {
            return "Kart ile odenildi";
        }

        public void Pay(double amount)
        {
            Console.WriteLine($"{amount} AZN odenildi");
        }
    }
}
