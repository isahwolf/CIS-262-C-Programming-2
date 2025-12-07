using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam3
{
    class PHEV : Auto
    {
        public double Range { get; }

        public override double Gallons
        {
            get 
            {
                double remainingmiles = Miles - Range;

                return remainingmiles / MPG;
            }
        }

        public PHEV(string name, double miles, double mPG, double range) : base(name, miles, mPG)
        {
            Range = range;
        }

    }
}
