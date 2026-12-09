using TumakovTasks1314;
using Xunit;

namespace TumakovTasks1314.Tests;

public class RationalNumberTests
{
    [Theory]
    [InlineData(2, 4, "1/2")]
    [InlineData(6, -9, "-2/3")]
    [InlineData(-4, -8, "1/2")]
    [InlineData(0, -5, "0")]
    [InlineData(10, 2, "5")]
    [InlineData(-7, 1, "-7")]
    public void Constructor_ValidArguments_NormalizesSignAndReducesFraction(
        int numerator, int denominator, string expectedString)
    {
        var rational = new RationalNumber(numerator, denominator);

        Assert.Equal(expectedString, rational.ToString());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    [InlineData(-5)]
    public void Constructor_ZeroDenominator_ThrowsArgumentException(int numerator)
    {
        Assert.Throws<ArgumentException>(() => new RationalNumber(numerator, 0));
    }

    [Fact]
    public void Constructor_IntMinValueWithNegativeDenominator_ThrowsOverflowException()
    {
        Assert.Throws<OverflowException>(() => new RationalNumber(int.MinValue, -1));
    }

    [Theory]
    [InlineData(1, 2, 2, 4, true)]
    [InlineData(-1, 2, 1, -2, true)]
    [InlineData(1, 3, 2, 3, false)]
    [InlineData(0, 1, 0, 5, true)]
    public void EqualityOperatorsAndEquals_TwoInstances_ReturnsExpectedResult(
        int num1, int den1, int num2, int den2, bool expectedEqual)
    {
        var first = new RationalNumber(num1, den1);
        var second = new RationalNumber(num2, den2);

        Assert.Equal(expectedEqual, first == second);
        Assert.Equal(!expectedEqual, first != second);
        Assert.Equal(expectedEqual, first.Equals(second));

        if (expectedEqual)
        {
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
        }
    }

    [Fact]
    public void EqualityOperatorsAndEquals_NullAndSameReference_HandledCorrectly()
    {
        RationalNumber? r1 = new RationalNumber(1, 2);
        RationalNumber? r2 = r1;
        RationalNumber? nullR1 = null;
        RationalNumber? nullR2 = null;

        Assert.True(r1 == r2);
        Assert.False(r1 != r2);
        Assert.True(nullR1 == nullR2);
        Assert.False(nullR1 != nullR2);
        Assert.False(r1 == nullR1);
        Assert.False(nullR1 == r1);
        Assert.True(r1 != nullR1);
        Assert.False(r1.Equals(null));
        Assert.False(r1.Equals("1/2"));
    }

    [Theory]
    [InlineData(2, 3, 1, 3, true)]
    [InlineData(1, 2, 1, 2, false)]
    [InlineData(-1, 2, -1, 3, false)]
    [InlineData(1, 3, -2, 3, true)]
    public void GreaterThanOperator_ReturnsExpectedResult(
        int num1, int den1, int num2, int den2, bool expected)
    {
        var first = new RationalNumber(num1, den1);
        var second = new RationalNumber(num2, den2);

        Assert.Equal(expected, first > second);
    }

    [Theory]
    [InlineData(1, 3, 2, 3, true)]
    [InlineData(1, 2, 1, 2, false)]
    [InlineData(-1, 2, -1, 3, true)]
    [InlineData(1, 3, -2, 3, false)]
    public void LessThanOperator_ReturnsExpectedResult(
        int num1, int den1, int num2, int den2, bool expected)
    {
        var first = new RationalNumber(num1, den1);
        var second = new RationalNumber(num2, den2);

        Assert.Equal(expected, first < second);
    }

    [Theory]
    [InlineData(2, 3, 1, 3, true)]
    [InlineData(1, 2, 2, 4, true)]
    [InlineData(1, 3, 2, 3, false)]
    public void GreaterThanOrEqualOperator_ReturnsExpectedResult(
        int num1, int den1, int num2, int den2, bool expected)
    {
        var first = new RationalNumber(num1, den1);
        var second = new RationalNumber(num2, den2);

        Assert.Equal(expected, first >= second);
    }

    [Theory]
    [InlineData(1, 3, 2, 3, true)]
    [InlineData(1, 2, 2, 4, true)]
    [InlineData(2, 3, 1, 3, false)]
    public void LessThanOrEqualOperator_ReturnsExpectedResult(
        int num1, int den1, int num2, int den2, bool expected)
    {
        var first = new RationalNumber(num1, den1);
        var second = new RationalNumber(num2, den2);

        Assert.Equal(expected, first <= second);
    }

    [Theory]
    [InlineData(1, 2, 1, 3, 5, 6)]
    [InlineData(1, 4, 1, 4, 1, 2)]
    [InlineData(-1, 2, 1, 2, 0, 1)]
    [InlineData(-2, 3, -1, 6, -5, 6)]
    public void AdditionOperator_ReturnsExpectedNormalizedResult(
        int num1, int den1, int num2, int den2, int expNum, int expDen)
    {
        var first = new RationalNumber(num1, den1);
        var second = new RationalNumber(num2, den2);
        var expected = new RationalNumber(expNum, expDen);

        RationalNumber actual = first + second;

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(1, 2, 1, 3, 1, 6)]
    [InlineData(1, 3, 1, 2, -1, 6)]
    [InlineData(3, 4, 3, 4, 0, 1)]
    public void SubtractionOperator_ReturnsExpectedNormalizedResult(
        int num1, int den1, int num2, int den2, int expNum, int expDen)
    {
        var first = new RationalNumber(num1, den1);
        var second = new RationalNumber(num2, den2);
        var expected = new RationalNumber(expNum, expDen);

        RationalNumber actual = first - second;

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(2, 3, 3, 4, 1, 2)]
    [InlineData(-2, 5, 5, 6, -1, 3)]
    [InlineData(-2, 3, -3, 2, 1, 1)]
    [InlineData(0, 1, 5, 7, 0, 1)]
    public void MultiplicationOperator_ReturnsExpectedNormalizedResult(
        int num1, int den1, int num2, int den2, int expNum, int expDen)
    {
        var first = new RationalNumber(num1, den1);
        var second = new RationalNumber(num2, den2);
        var expected = new RationalNumber(expNum, expDen);

        RationalNumber actual = first * second;

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(1, 2, 1, 4, 2, 1)]
    [InlineData(-2, 3, 4, 9, -3, 2)]
    [InlineData(0, 1, 3, 5, 0, 1)]
    public void DivisionOperator_NonZeroDivisor_ReturnsExpectedNormalizedResult(
        int num1, int den1, int num2, int den2, int expNum, int expDen)
    {
        var first = new RationalNumber(num1, den1);
        var second = new RationalNumber(num2, den2);
        var expected = new RationalNumber(expNum, expDen);

        RationalNumber actual = first / second;

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void DivisionOperator_ByZeroRational_ThrowsDivideByZeroException()
    {
        var first = new RationalNumber(1, 2);
        var zero = new RationalNumber(0, 1);

        Assert.Throws<DivideByZeroException>(() => first / zero);
    }

    [Theory]
    [InlineData(7, 3, 2, 3, 1, 3)]
    [InlineData(5, 2, 1, 1, 1, 2)]
    [InlineData(-7, 3, 2, 3, -1, 3)]
    [InlineData(4, 2, 1, 1, 0, 1)]
    public void RemainderOperator_NonZeroDivisor_ReturnsExpectedRemainder(
        int num1, int den1, int num2, int den2, int expNum, int expDen)
    {
        var first = new RationalNumber(num1, den1);
        var second = new RationalNumber(num2, den2);
        var expected = new RationalNumber(expNum, expDen);

        RationalNumber actual = first % second;

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void RemainderOperator_ByZeroRational_ThrowsDivideByZeroException()
    {
        var first = new RationalNumber(5, 2);
        var zero = new RationalNumber(0, 1);

        Assert.Throws<DivideByZeroException>(() => first % zero);
    }

    [Theory]
    [InlineData(1, 2, 3, 2)]
    [InlineData(-3, 2, -1, 2)]
    [InlineData(0, 1, 1, 1)]
    public void IncrementOperator_AddsOneToRationalNumber(
        int num, int den, int expNum, int expDen)
    {
        var number = new RationalNumber(num, den);
        var expected = new RationalNumber(expNum, expDen);

        number++;

        Assert.Equal(expected, number);
    }

    [Theory]
    [InlineData(3, 2, 1, 2)]
    [InlineData(1, 2, -1, 2)]
    [InlineData(0, 1, -1, 1)]
    public void DecrementOperator_SubtractsOneFromRationalNumber(
        int num, int den, int expNum, int expDen)
    {
        var number = new RationalNumber(num, den);
        var expected = new RationalNumber(expNum, expDen);

        number--;

        Assert.Equal(expected, number);
    }

    [Theory]
    [InlineData(0, 0, 1)]
    [InlineData(5, 5, 1)]
    [InlineData(-12, -12, 1)]
    public void ImplicitConversion_FromInt_CreatesRationalWithDenominatorOne(
        int value, int expNum, int expDen)
    {
        RationalNumber actual = value;
        var expected = new RationalNumber(expNum, expDen);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(7, 2, 3)]
    [InlineData(-7, 2, -3)]
    [InlineData(1, 3, 0)]
    [InlineData(10, 5, 2)]
    public void ExplicitConversion_ToInt_TruncatesTowardsZero(
        int num, int den, int expected)
    {
        var rational = new RationalNumber(num, den);

        int actual = (int)rational;

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(1, 2, 0.5f)]
    [InlineData(-3, 4, -0.75f)]
    [InlineData(0, 1, 0f)]
    public void ExplicitConversion_ToFloat_ReturnsExpectedFloat(
        int num, int den, float expected)
    {
        var rational = new RationalNumber(num, den);

        float actual = (float)rational;

        Assert.Equal(expected, actual, precision: 5);
    }

    [Theory]
    [InlineData(0.5f, 1, 2)]
    [InlineData(-0.75f, -3, 4)]
    [InlineData(0.125f, 1, 8)]
    [InlineData(0f, 0, 1)]
    [InlineData(2.5f, 5, 2)]
    public void ExplicitConversion_FromFloat_ReturnsExpectedReducedRational(
        float value, int expNum, int expDen)
    {
        var expected = new RationalNumber(expNum, expDen);

        var actual = (RationalNumber)value;

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    [InlineData(float.NegativeInfinity)]
    public void ExplicitConversion_FromNaNOrInfinity_ThrowsArgumentException(float invalidFloat)
    {
        Assert.Throws<ArgumentException>(() => (RationalNumber)invalidFloat);
    }
}