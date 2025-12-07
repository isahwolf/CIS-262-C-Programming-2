using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountInheritanceHierarchy
{
    internal class SavingsAccount : Account
    {
        public double InterestRate {  get; set; }

        public SavingsAccount(double balance, double interestRate) : base(balance)
        {
            InterestRate = (interestRate / 100);
        }


        public double CalculateInterest()
        {
            return Balance * InterestRate;
        }
    }
}
