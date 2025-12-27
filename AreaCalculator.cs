using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zamiralovaa.ex
{
    public class AreaCalculator
    {
        public static double CalculateCircleArea(double radius)
        {
            return Math.PI * radius * radius;
        }

        public static double CalculateSquareArea(double side)
        {
            return side * side;
        }

        public static string CompareAreas(double radius, double side)
        {
            double circleArea = CalculateCircleArea(radius);
            double squareArea = CalculateSquareArea(side);

            if (circleArea > squareArea)
                return $"Площадь круга ({circleArea:F2}) больше площади квадрата ({squareArea:F2})";
            else if (squareArea > circleArea)
                return $"Площадь квадрата ({squareArea:F2}) больше площади круга ({circleArea:F2})";
            else
                return $"Площади равны ({circleArea:F2})";
        }
    }
}
    

