using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic13_2
{
    internal class CheckingAccount : BankAccount
    {
        private double overdraftLimit;
        public double OverdraftLimit
        {
            get { return overdraftLimit; }
            set
            {
                if (value > 0)
                {
                    overdraftLimit = value;
                }
                else
                {
                    overdraftLimit = 0;
                }
            }
        }

        public CheckingAccount(int id, double balance, string owner, double overdraftLimit) : base(id, balance, owner)
        {
            this.overdraftLimit = OverdraftLimit;
        }
    }
}
