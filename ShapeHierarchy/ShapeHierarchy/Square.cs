using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeHierarchy
{
    class Square : TwoDimensionalShape
    {
        public Square(double size) : base(size)
        {

        }

        public override double Area
        {
            get
            {
                return Math.Pow(base.Side, 2);
            }
        }

        public override string ToString()
        {
            return "Square" + base.ToString();
        }
    }
}
