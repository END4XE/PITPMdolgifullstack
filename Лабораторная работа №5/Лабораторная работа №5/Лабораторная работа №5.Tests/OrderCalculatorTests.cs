using System;
using Xunit;
using LabWork5;

namespace LabWork5.Tests
{
    public class OrderCalculatorTests
    {
        // ============================================================
        // 1. ПОКРЫТИЕ ОПЕРАТОРОВ (2 теста — минимальный набор)
        // ============================================================

        [Fact]
        public void StatementCoverage_InvalidAmount_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                OrderCalculator.CalculateOrder(0m, false, false, false, 25));
        }

        [Fact]
        public void StatementCoverage_AllDiscountsAppliedAndCappedAt15_Returns4250()
        {
            decimal result = OrderCalculator.CalculateOrder(5000m, true, true, true, 65);
            Assert.Equal(4250m, result);
        }

        // ============================================================
        // 2. ПОКРЫТИЕ УСЛОВИЙ (5 тестов — каждое атомарное условие true и false)
        // ============================================================

        [Fact]
        public void ConditionCoverage_AmountZero_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                OrderCalculator.CalculateOrder(0m, false, false, false, 30));
        }

        [Theory]
        [InlineData(5000, true,  true,  true,  65, 4250)] // C2=T, C3=T, C4=T, C5=T, C7=T, C9=T
        [InlineData(2000, true,  true,  true,  18, 1800)] // C2=T, C3=F, C4=T, C5=F, C6=T, C7=F, C8=T, C9=F
        [InlineData(2000, false, true,  false, 30, 2000)] // C2=F, C4=T, C5=F, C6=F, C7=F, C8=F, C9=F
        [InlineData(4000, false, false, false, 30, 4000)] // C2=F, C4=F, C7=F, C8=F, C9=F
        public void ConditionCoverage_ValidInputs_ReturnsExpected(
            decimal amount,
            bool isRegistered,
            bool hasPromoCode,
            bool isFirstOrder,
            int age,
            decimal expected)
        {
            decimal result = OrderCalculator.CalculateOrder(
                amount, isRegistered, hasPromoCode, isFirstOrder, age);

            Assert.Equal(expected, result);
        }

        // ============================================================
        // 3. КОМБИНАТОРНОЕ ПОКРЫТИЕ УСЛОВИЙ (9 тестов по таблицам истинности)
        // ============================================================

        [Fact]
        public void CombinatorialCoverage_InvalidAmount_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                OrderCalculator.CalculateOrder(0m, false, false, false, 30));
        }

        [Theory]
        [InlineData(5000, true,  true,  true,  65, 4250)] // Усл1:(T,T) Усл2:(T,T,T) Усл3:(T,F)
        [InlineData(5000, false, true,  false, 18, 4500)] // Усл1:(F,T) Усл2:(T,T,F) Усл3:(F,T)
        [InlineData(2000, true,  true,  true,  30, 1900)] // Усл1:(T,F) Усл2:(T,F,T) Усл3:(F,F)
        [InlineData(2000, false, true,  false, 65, 1900)] // Усл1:(F,F) Усл2:(T,F,F) Усл3:(T,F)
        [InlineData(5000, true,  false, true,  18, 4250)] // Усл1:(T,T) Усл2:(F,T,T) Усл3:(F,T)
        [InlineData(4000, true,  false, false, 30, 4000)] // Усл1:(T,F) Усл2:(F,T,F) Усл3:(F,F)
        [InlineData(2000, false, false, true,  30, 2000)] // Усл1:(F,F) Усл2:(F,F,T) Усл3:(F,F)
        [InlineData(2000, false, false, false, 30, 2000)] // Усл1:(F,F) Усл2:(F,F,F) Усл3:(F,F)
        public void CombinatorialCoverage_AllFeasibleCombinations_ReturnsExpected(
            decimal amount,
            bool isRegistered,
            bool hasPromoCode,
            bool isFirstOrder,
            int age,
            decimal expected)
        {
            decimal result = OrderCalculator.CalculateOrder(
                amount, isRegistered, hasPromoCode, isFirstOrder, age);

            Assert.Equal(expected, result);
        }
    }
}
