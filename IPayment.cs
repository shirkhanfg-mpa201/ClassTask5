using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentSystem
{
    public interface IPayment
    {
        public void Pay(double amount);
        public string GetPaymentInfo();
    }
}
