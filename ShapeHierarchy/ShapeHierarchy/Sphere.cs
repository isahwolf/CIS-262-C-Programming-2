using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeHierarchy
{
    class Sphere : ThreeDimensionalShape
    {
        public Sphere(double size) : base(size) 
        { 

        }

        public override double Area
        {
            get 
            { 
                return (4* Math.PI * Math.Pow(base.Side, 2));
            }
        }

        public override double Volume
        {
            get
            {
                return ((4/3) * Math.PI * Math.Pow(base.Side, 3));
            }
        }

        public override string ToString()
        {
            return "Sphere" + base.ToString();
        }
    }
}
