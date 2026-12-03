namespace TumakovTasks12;

public class ComplexNumber
{
    private readonly double _realPart;
    private readonly double _imaginaryPart;

    public ComplexNumber(double realPart, double imaginaryPart)
    {
        if (!double.IsFinite(realPart) || !double.IsFinite(imaginaryPart))
            throw new ArgumentException("Действительная и мнимая части должны быть конечными числами.");

        _realPart = realPart;
        _imaginaryPart = imaginaryPart;
    }

    
    public static ComplexNumber operator +(ComplexNumber first, ComplexNumber second)
        => new ComplexNumber(first._realPart + second._realPart, first._imaginaryPart + second._imaginaryPart);

    public static ComplexNumber operator -(ComplexNumber first, ComplexNumber second)
        => new ComplexNumber(first._realPart - second._realPart, first._imaginaryPart - second._imaginaryPart);

    public static ComplexNumber operator *(ComplexNumber first, ComplexNumber second)
        => new ComplexNumber(
            first._realPart * second._realPart - first._imaginaryPart * second._imaginaryPart,
            first._realPart * second._imaginaryPart + first._imaginaryPart * second._realPart);


    public static bool operator ==(ComplexNumber first, ComplexNumber second)
    {
        if (ReferenceEquals(first, second))
            return true;

        if (first is null || second is null)
            return false;

        return first.Equals(second);
    }

    public static bool operator !=(ComplexNumber first, ComplexNumber second)
        => !(first == second);


    public override bool Equals(object? obj)
    {
        if (obj is not ComplexNumber other)
            return false;

        const double tolerance = 1e-9;
        return Math.Abs(_realPart - other._realPart) < tolerance
               && Math.Abs(_imaginaryPart - other._imaginaryPart) < tolerance;
    }

    public override int GetHashCode()
        => HashCode.Combine(Math.Round(_realPart, 9), Math.Round(_imaginaryPart, 9));

    public override string ToString()
    {
        if (_imaginaryPart == 0)
            return $"{_realPart}";

        if (_realPart == 0)
            return $"{_imaginaryPart}i";

        string sign = _imaginaryPart > 0 ? "+" : "-";

        return $"{_realPart} {sign} {Math.Abs(_imaginaryPart)}i";
    }

}
