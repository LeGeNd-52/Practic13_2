using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic13_2
{
    internal class SavingsAccount : BankAccount
    {
        private double savePercent;
        public double SavePercent
        {
            get { return savePercent; }
            set
            {
                if (value > 0)
                {
                    savePercent = value;
                }
                else
                {
                    savePercent = 0;
                }
            }
        }

        public SavingsAccount(int id, double balance, string owner, double savePercent) : base(id, balance, owner)
        {
            this.SavePercent = savePercent;
        }
    }
}
