using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Zamiralovaa.ex;

namespace Zamiralova.ex.Tests
{
    [TestClass]
    public class AreaCalculatorTests
    {
        [TestMethod]
        public void CompareAreas_CircleLarger_ReturnsCircleLargerMessage()
        {
            double radius = 5;
            double side = 4;
            string expected = "Площадь круга (78,54) больше площади квадрата (16,00)";

            string actual = AreaCalculator.CompareAreas(radius, side);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void CompareAreas_SquareLarger_ReturnsSquareLargerMessage()
        {
            double radius = 2;
            double side = 5;
            string expected = "Площадь квадрата (25,00) больше площади круга (12,57)";

            string actual = AreaCalculator.CompareAreas(radius, side);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void CompareAreas_EqualAreas_ReturnsEqualMessage()
        {
 
            double radius = Math.Sqrt(10 / Math.PI); 
            double side = Math.Sqrt(Math.PI * radius * radius); 
            string expected = "Площади равны (10,00)";

            string actual = AreaCalculator.CompareAreas(radius, side);

            Assert.AreEqual(expected, actual);
        }
    }
}