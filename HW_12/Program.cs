using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double radius = Convert.ToDouble(Console.ReadLine());
            double circumFerence = Circle.GetCircumference(radius);
            Console.WriteLine($"Длина окружности с радиусом {radius} = {circumFerence:F2}");

            double area = Circle.GetArea(radius);
            Console.WriteLine($"Площадь круга с радиусом {radius} = {area:F2}");


            double x = Convert.ToDouble(Console.ReadLine());
            double y = Convert.ToDouble(Console.ReadLine());
            double x0 = Convert.ToDouble(Console.ReadLine());
            double y0 = Convert.ToDouble(Console.ReadLine());

            bool result = Circle.IsPointInCircle(x, y, x0, y0, radius);
            if (result)
                Console.WriteLine($"Точка ({x}, {y}) принадлежит кругу с центром ({x0}, {y0}) и радиусом {radius}");
            else
                Console.WriteLine($"Точка ({x}, {y}) не принадлежит кругу с центром ({x0}, {y0}) и радиусом {radius}");
            Console.ReadKey();
        }
    }
}
