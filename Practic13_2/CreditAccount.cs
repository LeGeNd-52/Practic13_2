using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic13_2
{
    internal class CreditAccount : BankAccount
    {
        private double creditLimit;
        private int paymentTerm;

        public double CreditLimit
        {
            get { return creditLimit; }
            set
            {
                if (value > 0)
                {
                    creditLimit = value;
                }
                else
                {
                    creditLimit = 0;
                }
            }
        }

        public int PaymentTerm
        {
            get { return paymentTerm; }
            set
            {
                if (value > 0)
                {
                    paymentTerm = value;
                }
                else
                {
                    paymentTerm = 0;
                }
            }
        }

        public CreditAccount(int id, double balance, string owner, double creditLimit, int paymentTerm) : base(id, balance, owner)
        {
            this.creditLimit = creditLimit;
            this.paymentTerm = paymentTerm;
        }
    }
}
