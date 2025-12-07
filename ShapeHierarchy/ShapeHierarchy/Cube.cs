using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeHierarchy
{
    internal class Cube : ThreeDimensionalShape
    {
        public Cube(double size) : base(size)
        {

        }

        public override double Area
        {
            get
            {
                return (6 * Math.Pow(base.Side, 2));
            }
        }

        public override double Volume
        {
            get
            {
                return (Math.Pow(base.Side, 3));
            }
        }

        public override string ToString()
        {
            return "Cube" + base.ToString();
        }
    }
}
