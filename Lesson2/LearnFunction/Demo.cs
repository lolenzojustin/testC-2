using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnFunction
{
    internal class Demo
    {
        public double CalculateSRec(double width, double length)
        {
            var area = width * length;
            return area;
        }
        public double CalculateSCircle(double radius)
        {
            var area = 3.14 * radius * radius;
            return area;
        }

        public double CalculateSRec1(double width, double length, out double p, out double delta)
        {
            var area = width * length;
            p = (width + length) * 2;
            delta = length-width;
            return area;
        }

        public void ChangeValue(int value)
        {
            value += 10;
        }
        public void ChangeValue1(ref int value)
        {
            value += 10;
        }
    }
}
