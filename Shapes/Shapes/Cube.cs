using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shapes
{
    internal class Cube
    {
        //fields
        private double _surfaceArea;
        private double _volume;
        private double _size;

        //properties
        public double SurfaceArea
        {
            get
            {
                return 6 * Math.Pow(_size, 2);
            }
        }

        public double Volume
        {
            get
            {
                return Math.Pow(_size, 3);
            }
        }

        public double Size
        {
            get
            {
                return _size;
            }
            set
            {
                if (value >= 0)
                {
                    _size = value;
                }
            }
        }

        //methods
        public void Enlarge()
        {
            Size *= 1.10;
        }

        //constructors
        public Cube(double size)
        {
            Size = size;
        }
        public Cube()
        {
            Size = 1;
        }
    }
}
