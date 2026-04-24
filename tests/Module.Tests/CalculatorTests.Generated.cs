// =============================================================
// AUTO-GENERATED TESTS. DO NOT EDIT MANUALLY.
// Source: spec/calculator.yaml
// Generator: gen_tests.py
// =============================================================

using System;
using NUnit.Framework;
using Module.Core;

namespace Module.Tests
{
    [TestFixture]
    [Description("Автоматически сгенерированные тесты для Calculator")]
    public class CalculatorGeneratedTests
    {

        [Test]
        [Description("Класс эквивалентности: Положительные числа")]
        public void Add_Положительные_числа_Generated()
        {
            // Arrange
            var calculator = new Calculator();
            double expected = 8;

            // Act
            double actual = calculator.Add(5, 3);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        [Test]
        [Description("Класс эквивалентности: Отрицательные числа")]
        public void Add_Отрицательные_числа_Generated()
        {
            // Arrange
            var calculator = new Calculator();
            double expected = -5;

            // Act
            double actual = calculator.Add(-2, -3);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        [Test]
        [Description("Класс эквивалентности: Дробные числа")]
        public void Add_Дробные_числа_Generated()
        {
            // Arrange
            var calculator = new Calculator();
            double expected = 5.0;

            // Act
            double actual = calculator.Add(2.5, 2.5);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        [Test]
        [Description("Класс эквивалентности: Обычный случай")]
        public void Subtract_Обычный_случай_Generated()
        {
            // Arrange
            var calculator = new Calculator();
            double expected = 2;

            // Act
            double actual = calculator.Subtract(5, 3);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        [Test]
        [Description("Класс эквивалентности: Отрицательный результат")]
        public void Subtract_Отрицательный_результат_Generated()
        {
            // Arrange
            var calculator = new Calculator();
            double expected = -2;

            // Act
            double actual = calculator.Subtract(3, 5);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        [Test]
        [Description("Класс эквивалентности: Положительные числа")]
        public void Multiply_Положительные_числа_Generated()
        {
            // Arrange
            var calculator = new Calculator();
            double expected = 15;

            // Act
            double actual = calculator.Multiply(5, 3);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        [Test]
        [Description("Класс эквивалентности: С нулём")]
        public void Multiply_С_нул_м_Generated()
        {
            // Arrange
            var calculator = new Calculator();
            double expected = 0;

            // Act
            double actual = calculator.Multiply(5, 0);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        [Test]
        [Description("Класс эквивалентности: Обычное деление")]
        public void Divide_Обычное_деление_Generated()
        {
            // Arrange
            var calculator = new Calculator();
            double expected = 2.5;

            // Act
            double actual = calculator.Divide(5, 2);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        [Test]
        [Description("Класс эквивалентности: Деление на ноль")]
        public void Divide_Деление_на_ноль_Generated()
        {
            // Arrange
            var calculator = new Calculator();

            // Act & Assert
            Assert.Throws<DivideByZeroException>(() => calculator.Divide(5, 0));
        }

    }
}
