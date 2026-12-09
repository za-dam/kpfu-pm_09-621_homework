namespace TumakovTasks1314;

[DeveloperInfo("Daniar", DevelopmentDate = "2026-12-08")]
[DeveloperInfo("Metanit")]
public class RationalNumber
{
    private readonly int _numerator;
    private readonly int _denominator;

    public RationalNumber(int numerator, int denominator)
    {
        if (denominator == 0)
            throw new ArgumentException("Знаменатель не может быть равен нулю.", nameof(denominator));

        long num = numerator;
        long den = denominator;

        if (den < 0)
        {
            num = -num;
            den = -den;
        }

        long gcd = GreatestCommonDivisor(Math.Abs(num), den);
        num /= gcd;
        den /= gcd;

        checked
        {
            _numerator = (int)num;
            _denominator = (int)den;
        }
    }

    private static long GreatestCommonDivisor(long a, long b)
    {
        while (b != 0)
        {
            long temp = b;
            b = a % b;
            a = temp;
        }
        return a == 0 ? 1 : a;
    }

    private RationalNumber(int numerator, int denominator, bool isNormalized)
    {
        _numerator = numerator;
        _denominator = denominator;
    }

    private static RationalNumber CreateFromLong(long numerator, long denominator)
    {
        if (denominator == 0)
            throw new DivideByZeroException("Знаменатель не может быть равен нулю.");

        if (denominator < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        long gcd = GreatestCommonDivisor(Math.Abs(numerator), denominator);
        numerator /= gcd;
        denominator /= gcd;

        return checked(new RationalNumber((int)numerator, (int)denominator, isNormalized: true));
    }



    public static bool operator ==(RationalNumber? first, RationalNumber? second)
    {
        if (ReferenceEquals(first, second))
            return true;

        if (first is null || second is null)
            return false;

        return first.Equals(second);
    }

    public static bool operator !=(RationalNumber? first, RationalNumber? second)
        => !(first == second);

    public override bool Equals(object? obj)
    {
        if (obj is not RationalNumber other)
            return false;

        return _numerator == other._numerator && _denominator == other._denominator;
    }

    public override int GetHashCode()
        => HashCode.Combine(_numerator, _denominator);

    public override string ToString()
        => _denominator == 1 ? $"{_numerator}" : $"{_numerator}/{_denominator}";

    public static bool operator >(RationalNumber first, RationalNumber second)
        => (long)first._numerator * second._denominator > (long)second._numerator * first._denominator;

    public static bool operator <(RationalNumber first, RationalNumber second)
        => (long)first._numerator * second._denominator < (long)second._numerator * first._denominator;

    public static bool operator >=(RationalNumber first, RationalNumber second)
        => !(first < second);

    public static bool operator <=(RationalNumber first, RationalNumber second)
        => !(first > second);


    public static RationalNumber operator +(RationalNumber first, RationalNumber second)
        => CreateFromLong(
            (long)first._numerator * second._denominator + (long)second._numerator * first._denominator,
            (long)first._denominator * second._denominator);

    public static RationalNumber operator -(RationalNumber first, RationalNumber second)
        => CreateFromLong(
            (long)first._numerator * second._denominator - (long)second._numerator * first._denominator,
            (long)first._denominator * second._denominator);

    public static RationalNumber operator *(RationalNumber first, RationalNumber second)
        => CreateFromLong(
            (long)first._numerator * second._numerator,
            (long)first._denominator * second._denominator);

    public static RationalNumber operator /(RationalNumber first, RationalNumber second)
        => CreateFromLong(
            (long)first._numerator * second._denominator,
            (long)first._denominator * second._numerator);

    public static RationalNumber operator %(RationalNumber first, RationalNumber second)
    {
        if (second._numerator == 0)
            throw new DivideByZeroException("Нельзя делить на нулевую дробь.");

        int wholePart = (int)(first / second);
        return first - second * wholePart;
    }

    public static RationalNumber operator ++(RationalNumber number)
        => CreateFromLong((long)number._numerator + number._denominator, number._denominator);

    public static RationalNumber operator --(RationalNumber number)
        => CreateFromLong((long)number._numerator - number._denominator, number._denominator);


    public static implicit operator RationalNumber(int value)
        => new RationalNumber(value, 1);

    public static explicit operator int(RationalNumber number)
        => number._numerator / number._denominator;

    public static explicit operator float(RationalNumber number)
        => (float)number._numerator / number._denominator;

    public static explicit operator RationalNumber(float value)
    {
        if (float.IsNaN(value) || float.IsInfinity(value))
            throw new ArgumentException("Невозможно преобразовать бесконечность или NaN в дробь.", nameof(value));

        const long scale = 1_000_000;
        long numerator = (long)Math.Round(value * scale);
        return CreateFromLong(numerator, scale);
    }
}
