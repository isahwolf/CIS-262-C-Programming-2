using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam3
{
    abstract class Vehicle
    {
        public string Name { get; }

        public virtual double Speed { get; }

        public double Miles { get; }

        public double Hours
        {
            get
            {
                return Miles / Speed;
            }
        }

        public Vehicle(string name, double miles) 
        { 
            Name = name;
            Miles = miles;

        }

    }
}
