using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam3
{
    class Auto : Vehicle
    {
        public virtual double Gallons 
        { 
            get
            {
                return Miles / MPG;
            }
        }

        public double MPG { get; } = 65;

        public double Cost 
        { 
            get
            {
                return Gallons * 4.00;
            }
        }

        public override double Speed
        {
            get
            {
                return 65;
            }
        }
        public Auto(string name, double miles, double mPG) : base(name, miles)
        {
            MPG = mPG;
        }
    }
}
