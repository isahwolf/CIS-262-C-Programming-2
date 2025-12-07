using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountInheritanceHierarchy
{
    internal class CheckingAccount : Account
    {
        public double Fee { get; set; }


        public CheckingAccount(double balance, double fee) : base(balance)
        {
            Fee = fee;
        }

        public override void Credit(double amount)
        {
            base.Credit(amount);
            Balance -= Fee;
        }

        public override void Debit(double amount)
        {
            if (amount < Balance)
            {
                base.Debit(amount);
                Balance -= Fee;
            }
            else
            {
                Console.WriteLine("Debit amount exceeded account balance.");
            }
        }
    }
}
