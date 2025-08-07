using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions.Classes
{
    public class Circle
    {
        private double Radius;

        public void SetRadius(double value)
        { 
            if (value < 0)
            {
                throw new InvalidRadiusException(value);
            }
            Radius = value;
        }

        public double GetRadius()
        {
            return Radius;
        }


        public Circle(double radius)
        {
            SetRadius(radius);
        }

        public override string ToString()
        {
            return $"Circle with radius: {Radius}";
        }
    }
}
