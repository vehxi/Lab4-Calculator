using NUnit.Framework;
using Module.Core;
using System;

namespace Module.Tests
{
    [TestFixture]
    public class CalculatorTests
    {
        private Calculator _calculator;

        [SetUp]
        public void Setup()
        {
            _calculator = new Calculator();
        }

        [TestCase(5, 3, 8)]
        [TestCase(-2, 2, 0)]
        [TestCase(2.5, 2.5, 5.0)]
        public void Add_ShouldReturnCorrectSum(double a, double b, double expected)
        {
            Assert.AreEqual(expected, _calculator.Add(a, b));
        }

        [Test]
        public void Subtract_ShouldReturnCorrectDifference()
        {
            Assert.AreEqual(2, _calculator.Subtract(5, 3));
        }

        [Test]
        public void Multiply_ShouldReturnCorrectProduct()
        {
            Assert.AreEqual(15, _calculator.Multiply(5, 3));
        }

        [Test]
        public void Divide_ShouldReturnCorrectQuotient()
        {
            Assert.AreEqual(2.5, _calculator.Divide(5, 2));
        }

        [Test]
        public void Divide_ByZero_ShouldThrowDivideByZeroException()
        {
            Assert.Throws<DivideByZeroException>(() => _calculator.Divide(5, 0));
        }
    }
}