using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic13_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CheckingAccount Anna = new CheckingAccount(0, 367864.43, "Fedorova Ekaterina Pavlovna", 50000);
            CreditAccount Oleg = new CreditAccount(1, 36089.89, "Sokolov Dmitrii Igorevich", 100000, 48);
            SavingsAccount Yaroslav = new SavingsAccount(2, 3789563.27, "Kuznetskaya Anna Mikhailovna", 9);
            BankAccount Platon = new BankAccount(3, 37953.27, "Ivanov Petr Sidorovich");

            Anna.Add(402032);
            Anna.ShowBalance();
            Oleg.Withdraw(2000);
            Oleg.ShowBalance();
            Yaroslav.Add(60112);
            Yaroslav.ShowBalance();
            Platon.Withdraw(-390909);
            Platon.ShowBalance();
        }
    }
}
