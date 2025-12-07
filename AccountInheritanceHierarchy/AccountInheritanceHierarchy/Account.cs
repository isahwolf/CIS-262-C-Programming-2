using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountInheritanceHierarchy
{
    internal class Account
    {
        public double Balance { get; set; }

        public Account(double balance)
        {
            if (balance >= 0)
            {
                Balance = balance;
            }
            else
            {
                throw new ArgumentException("Balance must be greater than or equal to 0.");
            }
        }

        public virtual void Credit(double amount)
        {
            Balance += amount;
        }

        public virtual void Debit(double amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
            }
            else
            {
                Console.WriteLine("Debit amount exceeded account balance.");
            }
        }
    }

}
