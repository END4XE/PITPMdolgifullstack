using System;
using System.Collections.Generic;
using FluentAssertions;
using FractionLib;
using Xunit;

namespace FractionLib.Tests
{
    public class FractionTests
    {
        // ============================================================
        // 1. КОНСТРУКТОР И СВОЙСТВА (Numerator, Denominator)
        // ============================================================

        [Fact]
        public void Constructor_ZeroDenominator_ThrowsDivideByZeroException()
        {
            // Arrange
            int numerator = 5;
            int denominator = 0;

            // Act
            Action act = () => _ = new Fraction(numerator, denominator);

            // Assert
            act.Should()
               .Throw<DivideByZeroException>()
               .WithMessage("Denominator cannot be zero.");
        }

        [Theory]
        [InlineData(2, 4, 1, 2)]       // Сокращение положительной дроби
        [InlineData(-4, 6, -2, 3)]     // Отрицательный числитель
        [InlineData(4, -6, -2, 3)]     // Отрицательный знаменатель -> перенос знака
        [InlineData(-4, -6, 2, 3)]     // Оба отрицательные -> положительная дробь
        [InlineData(0, 5, 0, 1)]       // Нулевой числитель
        [InlineData(0, -5, 0, 1)]      // Нулевой числитель и отрицательный знаменатель
        [InlineData(7, 1, 7, 1)]       // Целое число
        public void Constructor_ValidValues_NormalizesAndReducesFraction(
            int numerator, int denominator, int expectedNumerator, int expectedDenominator)
        {
            // Arrange & Act
            var fraction = new Fraction(numerator, denominator);

            // Assert
            fraction.Numerator.Should().Be(expectedNumerator);
            fraction.Denominator.Should().Be(expectedDenominator);
        }

        // ============================================================
        // 2. АРИФМЕТИЧЕСКИЕ ОПЕРАТОРЫ (+, -, *, /) С [MemberData]
        // ============================================================

        public static IEnumerable<object[]> AdditionTestData => new List<object[]>
        {
            new object[] { new Fraction(1, 2), new Fraction(1, 3), new Fraction(5, 6) },
            new object[] { new Fraction(1, 4), new Fraction(1, 4), new Fraction(1, 2) },
            new object[] { new Fraction(-1, 2), new Fraction(1, 2), new Fraction(0, 1) },
            new object[] { new Fraction(-2, 3), new Fraction(-1, 6), new Fraction(-5, 6) }
        };

        [Theory]
        [MemberData(nameof(AdditionTestData))]
        public void AdditionOperator_ValidFractions_ReturnsExpectedSum(
            Fraction a, Fraction b, Fraction expected)
        {
            // Arrange (данные переданы из MemberData)

            // Act
            var result = a + b;

            // Assert
            result.Should().Be(expected);
        }

        public static IEnumerable<object[]> SubtractionTestData => new List<object[]>
        {
            new object[] { new Fraction(3, 4), new Fraction(1, 4), new Fraction(1, 2) },
            new object[] { new Fraction(1, 3), new Fraction(1, 2), new Fraction(-1, 6) },
            new object[] { new Fraction(2, 5), new Fraction(2, 5), new Fraction(0, 1) },
            new object[] { new Fraction(1, 2), new Fraction(-1, 2), new Fraction(1, 1) }
        };

        [Theory]
        [MemberData(nameof(SubtractionTestData))]
        public void SubtractionOperator_ValidFractions_ReturnsExpectedDifference(
            Fraction a, Fraction b, Fraction expected)
        {
            // Arrange

            // Act
            var result = a - b;

            // Assert
            result.Should().Be(expected);
        }

        public static IEnumerable<object[]> MultiplicationTestData => new List<object[]>
        {
            new object[] { new Fraction(2, 3), new Fraction(3, 4), new Fraction(1, 2) },
            new object[] { new Fraction(-2, 5), new Fraction(5, 6), new Fraction(-1, 3) },
            new object[] { new Fraction(0, 1), new Fraction(7, 9), new Fraction(0, 1) },
            new object[] { new Fraction(-3, 2), new Fraction(-4, 9), new Fraction(2, 3) }
        };

        [Theory]
        [MemberData(nameof(MultiplicationTestData))]
        public void MultiplicationOperator_ValidFractions_ReturnsExpectedProduct(
            Fraction a, Fraction b, Fraction expected)
        {
            // Arrange

            // Act
            var result = a * b;

            // Assert
            result.Should().Be(expected);
        }

        public static IEnumerable<object[]> DivisionTestData => new List<object[]>
        {
            new object[] { new Fraction(1, 2), new Fraction(1, 4), new Fraction(2, 1) },
            new object[] { new Fraction(-3, 4), new Fraction(3, 2), new Fraction(-1, 2) },
            new object[] { new Fraction(0, 1), new Fraction(5, 7), new Fraction(0, 1) },
            new object[] { new Fraction(-2, 3), new Fraction(-4, 9), new Fraction(3, 2) }
        };

        [Theory]
        [MemberData(nameof(DivisionTestData))]
        public void DivisionOperator_ValidFractions_ReturnsExpectedQuotient(
            Fraction a, Fraction b, Fraction expected)
        {
            // Arrange

            // Act
            var result = a / b;

            // Assert
            result.Should().Be(expected);
        }

        [Fact]
        public void DivisionOperator_ByZeroFraction_ThrowsDivideByZeroException()
        {
            // Arrange
            var a = new Fraction(3, 4);
            var zero = new Fraction(0, 1);

            // Act
            Action act = () => _ = a / zero;

            // Assert
            act.Should()
               .Throw<DivideByZeroException>()
               .WithMessage("Cannot divide by zero.");
        }

        // ============================================================
        // 3. ПРЕОБРАЗОВАНИЕ ТИПОВ И СТРОКОВОЕ ПРЕДСТАВЛЕНИЕ
        // ============================================================

        [Theory]
        [InlineData(1, 2, 0.5)]
        [InlineData(-3, 4, -0.75)]
        [InlineData(0, 5, 0.0)]
        [InlineData(5, 2, 2.5)]
        public void ToDouble_ReturnsExpectedDoubleValue(
            int numerator, int denominator, double expected)
        {
            // Arrange
            var fraction = new Fraction(numerator, denominator);

            // Act
            double result = fraction.ToDouble();

            // Assert
            result.Should().BeApproximately(expected, 1e-9);
        }

        [Theory]
        [InlineData(7, 2, 3)]
        [InlineData(-7, 2, -3)]
        [InlineData(1, 3, 0)]
        [InlineData(6, 3, 2)]
        public void ToInt_ReturnsTruncatedIntegerValue(
            int numerator, int denominator, int expected)
        {
            // Arrange
            var fraction = new Fraction(numerator, denominator);

            // Act
            int result = fraction.ToInt();

            // Assert
            result.Should().Be(expected);
        }

        [Theory]
        [InlineData(1, 2, "1/2")]
        [InlineData(-2, 4, "-1/2")]
        [InlineData(3, -9, "-1/3")]
        [InlineData(0, 7, "0/1")]
        public void ToString_ReturnsFormattedString(
            int numerator, int denominator, string expected)
        {
            // Arrange
            var fraction = new Fraction(numerator, denominator);

            // Act
            string result = fraction.ToString();

            // Assert
            result.Should().Be(expected);
        }

        // ============================================================
        // 4. СРАВНЕНИЕ, РАВЕНСТВО И ХЕШ-КОД
        // ============================================================

        [Theory]
        [InlineData(1, 2, 2, 4, true)]
        [InlineData(-1, 2, 1, -2, true)]
        [InlineData(1, 2, 1, 3, false)]
        [InlineData(1, 2, 3, 2, false)]
        public void Equals_Fraction_ReturnsExpectedResult(
            int n1, int d1, int n2, int d2, bool expected)
        {
            // Arrange
            var f1 = new Fraction(n1, d1);
            var f2 = new Fraction(n2, d2);

            // Act
            bool result = f1.Equals(f2);

            // Assert
            result.Should().Be(expected);
        }

        [Fact]
        public void Equals_Object_WithEqualFraction_ReturnsTrue()
        {
            // Arrange
            var f1 = new Fraction(1, 2);
            object f2 = new Fraction(2, 4);

            // Act
            bool result = f1.Equals(f2);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public void Equals_Object_WithDifferentFraction_ReturnsFalse()
        {
            // Arrange
            var f1 = new Fraction(1, 2);
            object f2 = new Fraction(2, 3);

            // Act
            bool result = f1.Equals(f2);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public void Equals_Object_WithNullOrDifferentType_ReturnsFalse()
        {
            // Arrange
            var fraction = new Fraction(1, 2);
            object? nullObj = null;
            object otherType = "1/2";

            // Act
            bool equalsNull = fraction.Equals(nullObj);
            bool equalsOtherType = fraction.Equals(otherType);

            // Assert
            equalsNull.Should().BeFalse();
            equalsOtherType.Should().BeFalse();
        }

        [Fact]
        public void GetHashCode_EqualFractions_ReturnSameHashCode()
        {
            // Arrange
            var f1 = new Fraction(1, 2);
            var f2 = new Fraction(3, 6);

            // Act
            int hash1 = f1.GetHashCode();
            int hash2 = f2.GetHashCode();

            // Assert
            hash1.Should().Be(hash2);
        }

        [Theory]
        [InlineData(1, 3, 1, 2, -1)] // меньше -> отрицательное
        [InlineData(1, 2, 2, 4, 0)]  // равны -> 0
        [InlineData(3, 4, 1, 2, 1)]  // больше -> положительное
        [InlineData(-1, 2, 1, 4, -1)]
        public void CompareTo_ReturnsCorrectSign(
            int n1, int d1, int n2, int d2, int expectedSign)
        {
            // Arrange
            var f1 = new Fraction(n1, d1);
            var f2 = new Fraction(n2, d2);

            // Act
            int result = f1.CompareTo(f2);

            // Assert
            Math.Sign(result).Should().Be(expectedSign);
        }
    }
}
