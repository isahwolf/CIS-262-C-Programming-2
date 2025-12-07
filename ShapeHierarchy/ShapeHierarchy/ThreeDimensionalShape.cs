using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeHierarchy
{
    abstract class ThreeDimensionalShape : Shape
    {
        public ThreeDimensionalShape(double size) : base(size) 
        { 

        }

        public override abstract double Area { get; }
        public abstract double Volume { get; }

        public override string ToString()
        {
            return " is a Three Dimensional Shape.";
        }
    }
}
