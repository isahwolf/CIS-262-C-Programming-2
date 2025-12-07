using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeHierarchy
{
    internal class Circle : TwoDimensionalShape
    {
        public Circle(double size) : base(size)
        {

        }

        public override double Area
        {
            get
            {
                return Math.PI * Math.Pow(base.Side,2);
            }
        }

        public override string ToString()
        {
            return "Circle" + base.ToString();
        }
    }
}
