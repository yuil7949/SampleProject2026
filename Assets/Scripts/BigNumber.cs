using System;
using UnityEngine;

public readonly struct BigNumber : IEquatable<BigNumber>
{
    private readonly double _value;
    public double Value => _value;

    public const double MaxValue = double.MaxValue;
    public const double MinValue = double.MinValue;

    public static readonly BigNumber Zero = new(0d);
    public static readonly BigNumber One = new(1d);

    private const double RelativeEpsilon = 1e-12;

    public BigNumber(double value)
    {
        if (double.IsNaN(value))
        {
            _value = 0d;
            Debug.LogException(new Exception("NaN assigned to BigNumber"));
        }
        else if (double.IsPositiveInfinity(value) || value > MaxValue)
        {
            _value = MaxValue;
        }
        else if (double.IsNegativeInfinity(value) || value < MinValue)
        {
            _value = MinValue;
        }
        else
        {
            _value = value;
        }
    }

    public static BigNumber operator +(BigNumber a, BigNumber b) => new(a._value + b._value);
    public static BigNumber operator +(BigNumber a, double b) => new(a._value + b);
    public static BigNumber operator +(double a, BigNumber b) => new(a + b._value);

    public static BigNumber operator -(BigNumber a, BigNumber b) => new(a._value - b._value);
    public static BigNumber operator -(BigNumber a, double b) => new(a._value - b);
    public static BigNumber operator -(double a, BigNumber b) => new(a - b._value);

    public static BigNumber operator *(BigNumber a, BigNumber b) => new(a._value * b._value);
    public static BigNumber operator *(BigNumber a, double b) => new(a._value * b);
    public static BigNumber operator *(double a, BigNumber b) => new(a * b._value);

    public static BigNumber operator /(BigNumber a, BigNumber b) => new(a._value / b._value);
    public static BigNumber operator /(BigNumber a, double b) => new(a._value / b);
    public static BigNumber operator /(double a, BigNumber b) => new(a / b._value);

    // <summary>
    // 오차 값에 따른 비교 연산 처리
    // </summary>
    public static bool operator ==(BigNumber a, BigNumber b)
    {
        double diff = Math.Abs(a._value - b._value);
        if (diff == 0d) return true;

        double max = Math.Max(Math.Abs(a._value), Math.Abs(b._value));
        return diff <= max * RelativeEpsilon;
    }
    public static bool operator ==(BigNumber a, double b) => a == new BigNumber(b);
    public static bool operator ==(double a, BigNumber b) => new BigNumber(a) == b;

    public static bool operator !=(BigNumber a, BigNumber b) => !(a == b);
    public static bool operator !=(BigNumber a, double b) => !(a == b);
    public static bool operator !=(double a, BigNumber b) => !(a == b);

    public static bool operator <(BigNumber a, BigNumber b) => a._value < b._value && !(a == b);
    public static bool operator <(BigNumber a, double b) => a._value < b && !(a == b);
    public static bool operator <(double a, BigNumber b) => new BigNumber(a) < b;

    public static bool operator >(BigNumber a, BigNumber b) => a._value > b._value && !(a == b);
    public static bool operator >(BigNumber a, double b) => a._value > b && !(a == b);
    public static bool operator >(double a, BigNumber b) => new BigNumber(a) > b;

    public static bool operator <=(BigNumber a, BigNumber b) => a._value < b._value || a == b;
    public static bool operator <=(BigNumber a, double b) => a._value < b || a == b;
    public static bool operator <=(double a, BigNumber b) => new BigNumber(a) <= b;

    public static bool operator >=(BigNumber a, BigNumber b) => a._value > b._value || a == b;
    public static bool operator >=(BigNumber a, double b) => a._value > b || a == b;
    public static bool operator >=(double a, BigNumber b) => new BigNumber(a) >= b;

    public static implicit operator BigNumber(double value) => new(value);

    public bool Equals(BigNumber other) => this == other;
    public override bool Equals(object obj) => obj is BigNumber other && Equals(other);
    public override int GetHashCode() => _value.GetHashCode();
    public override string ToString() => _value.ToString();
}