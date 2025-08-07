using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions.Classes
{
    public class InvalidRadiusException : Exception
    {
        public InvalidRadiusException()
            : base("Invalid radius value provided.")
        {
            Console.WriteLine("An invalid radius value was provided.");
        }

        public InvalidRadiusException(double radius)
            : base($"Invalid radius value: {radius}. Radius must be a non-negative number.")
        {
            Console.WriteLine($"An invalid radius value was provided: {radius}");
        }
    }
}
