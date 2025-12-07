using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeHierarchy
{
    abstract class TwoDimensionalShape : Shape
    {
        public TwoDimensionalShape(double side) : base(side)
        { 
        }

        public override abstract double Area {  get; }
        public override string ToString()
        {
            return " is a Two Dimensional Shape.";
        }
    }
}
