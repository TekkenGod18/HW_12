using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_12
{
    public static class Circle
    {
        public static double GetCircumference(double radius)
        {
            return 2 * Math.PI * radius;
        }

        public static double GetArea(double radius)
        {
            return Math.PI * Math.Pow(radius, 2);
        }

        public static bool IsPointInCircle(double x, double y, double x0, double y0, double r)
        {
            if (r < 0)
                throw new ArgumentException("Радиус не может быть отрицательным");
            double distanceSquared = Math.Pow(x - x0, 2) + Math.Pow(y - y0, 2);
            return distanceSquared <= Math.Pow(r, 2);
        }
    }
}
