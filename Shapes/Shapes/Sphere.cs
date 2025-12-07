using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shapes
{
    internal class Sphere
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
                return 4 * Math.PI * Math.Pow(_size, 2);
            }
        }

        public double Volume 
        { 
            get 
            {
                return (4.0/3.0) * Math.PI * Math.Pow(_size, 3);
                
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

        public Sphere(double size)
        {
            Size = size;
        }
        public Sphere()
        {
            Size = 1;
        }
    }
}
