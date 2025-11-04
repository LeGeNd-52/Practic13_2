using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic13_2
{
    internal class BankAccount
    {
        private int id;
        private double balance;
        private string owner;

        public int Id
        {
            get { return id; }
            set
            {
                if (value > 0)
                {
                    id = value;
                }
                else
                {
                    id = 0;
                }
            }
        }
        public double Balance
        {
            get { return balance; }
            set
            {
                if (value > 0)
                {
                    balance = value;
                }
                else
                {
                    balance = 0;
                }
            }
        }
        public string Owner { get; set; }

        public BankAccount(int id, double balance, string owner)
        {
            this.Id = id;
            this.Balance = balance;
            this.Owner = owner;
        }

        public void Add(double sum)
        {
            if (sum > 0)
            {
                Balance = Balance + sum;
            }
        }
        public void Withdraw(double sum)
        {
            if (sum > 0)
            {
                Balance = Balance - sum;
            }
        }
        public void ShowBalance()
        {
            Console.WriteLine($"Баланс клиента {Id} составляет {Balance}");
        }
    }
}
