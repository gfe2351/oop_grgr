using System;

namespace FractionCalculator;

public class Fraction : IEquatable<Fraction>, IComparable<Fraction>
{
    private int numerator;
    private int denominator;

    public int Numerator => numerator;
    public int Denominator => denominator;

    public Fraction(int numerator, int denominator, bool autoSimplify = true)
    {
        if (denominator == 0)
            throw new ArgumentException("Знаменатель не может быть равен нулю!", nameof(denominator));

        this.numerator = numerator;
        this.denominator = denominator;

        if (autoSimplify)
        {
            Simplify();
        }
    }

    private static long GCD(long a, long b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);

        while (b != 0)
        {
            long temp = b;
            b = a % b;
            a = temp;
        }

        return a;
    }

    private static Fraction FromLong(long num, long den)
    {
        if (den == 0)
            throw new ArgumentException("Знаменатель не может быть равен нулю!");

        if (den < 0)
        {
            num = checked(-num);
            den = checked(-den);
        }

        if (num == 0)
        {
            return new Fraction(0, 1);
        }

        long gcd = GCD(num, den);
        num /= gcd;
        den /= gcd;

        if (num < int.MinValue || num > int.MaxValue || den < int.MinValue || den > int.MaxValue)
        {
            throw new OverflowException("Результат вычисления вышел за пределы диапазона типа int.");
        }

        return new Fraction((int)num, (int)den, autoSimplify: false);
    }

    /// <summary>
    /// Задача 8. Сокращение дроби до несократимого вида.
    /// </summary>
    public void Simplify()
    {
        long num = numerator;
        long den = denominator;

        if (den < 0)
        {
            num = -num;
            den = -den;
        }

        if (num == 0)
        {
            numerator = 0;
            denominator = 1;
            return;
        }

        long gcd = GCD(num, den);
        if (gcd != 0)
        {
            num /= gcd;
            den /= gcd;
        }

        if (num < int.MinValue || num > int.MaxValue || den < int.MinValue || den > int.MaxValue)
        {
            throw new OverflowException("Дробь невозможно представить в пределах типа int после нормализации знака.");
        }

        numerator = (int)num;
        denominator = (int)den;
    }

    /// <summary>
    /// Задача 3. Вывод дроби в консоль.
    /// </summary>
    public void Display()
    {
        Console.WriteLine(ToString());
    }

    /// <summary>
    /// Задача 4. Сложение двух дробей.
    /// </summary>
    public Fraction Add(Fraction other)
    {
        ArgumentNullException.ThrowIfNull(other);

        long num = checked((long)numerator * other.denominator + (long)other.numerator * denominator);
        long den = checked((long)denominator * other.denominator);

        return FromLong(num, den);
    }

    /// <summary>
    /// Задача 5. Вычитание двух дробей.
    /// </summary>
    public Fraction Subtract(Fraction other)
    {
        ArgumentNullException.ThrowIfNull(other);

        long num = checked((long)numerator * other.denominator - (long)other.numerator * denominator);
        long den = checked((long)denominator * other.denominator);

        return FromLong(num, den);
    }

    /// <summary>
    /// Задача 6. Умножение двух дробей.
    /// </summary>
    public Fraction Multiply(Fraction other)
    {
        ArgumentNullException.ThrowIfNull(other);

        long num = checked((long)numerator * other.numerator);
        long den = checked((long)denominator * other.denominator);

        return FromLong(num, den);
    }

    /// <summary>
    /// Задача 7. Деление двух дробей с проверкой деления на ноль.
    /// </summary>
    public Fraction Divide(Fraction other)
    {
        ArgumentNullException.ThrowIfNull(other);

        if (other.numerator == 0)
            throw new DivideByZeroException("Делить на ноль нельзя!");

        long num = checked((long)numerator * other.denominator);
        long den = checked((long)denominator * other.numerator);

        return FromLong(num, den);
    }

    /// <summary>
    /// Задача 9. Сравнение двух дробей (-1, 0, 1).
    /// </summary>
    public int Compare(Fraction other)
    {
        ArgumentNullException.ThrowIfNull(other);

        long n1 = numerator;
        long d1 = denominator;
        if (d1 < 0) { n1 = -n1; d1 = -d1; }

        long n2 = other.numerator;
        long d2 = other.denominator;
        if (d2 < 0) { n2 = -n2; d2 = -d2; }

        long left = n1 * d2;
        long right = n2 * d1;

        return left.CompareTo(right);
    }

    public int CompareTo(Fraction? other)
    {
        if (other is null) return 1;
        return Compare(other);
    }

    /// <summary>
    /// Задача 10. Преобразование неправильной дроби в смешанное число.
    /// </summary>
    public string ToMixedNumber()
    {
        Fraction normalized = FromLong(numerator, denominator);
        int whole = normalized.numerator / normalized.denominator;
        int remainder = Math.Abs(normalized.numerator % normalized.denominator);

        if (remainder == 0)
            return whole.ToString();

        if (whole == 0)
            return $"{normalized.numerator}/{normalized.denominator}";

        return $"{whole} {remainder}/{normalized.denominator}";
    }

    /// <summary>
    /// Преобразование дроби в десятичное число (double).
    /// </summary>
    public double ToDouble()
    {
        return (double)numerator / denominator;
    }

    /// <summary>
    /// Преобразование дроби в десятичное число высокой точности (decimal).
    /// </summary>
    public decimal ToDecimal()
    {
        return (decimal)numerator / denominator;
    }

    /// <summary>
    /// Возведение дроби в целую степень (положительную, нулевую или отрицательную).
    /// </summary>
    public Fraction Power(int exponent)
    {
        Fraction baseFraction = FromLong(numerator, denominator);

        if (exponent == 0)
        {
            return new Fraction(1, 1);
        }

        if (exponent < 0)
        {
            if (baseFraction.numerator == 0)
                throw new DivideByZeroException("Невозможно возвести ноль в отрицательную степень!");

            baseFraction = baseFraction.Reciprocal();
            if (exponent == int.MinValue)
                throw new OverflowException("Слишком большая степень для вычисления.");

            exponent = -exponent;
        }

        long resNum = 1;
        long resDen = 1;
        long curNum = baseFraction.numerator;
        long curDen = baseFraction.denominator;
        int exp = exponent;

        checked
        {
            while (exp > 0)
            {
                if ((exp & 1) == 1)
                {
                    resNum *= curNum;
                    resDen *= curDen;
                }

                exp >>= 1;
                if (exp > 0)
                {
                    curNum *= curNum;
                    curDen *= curDen;
                }
            }
        }

        return FromLong(resNum, resDen);
    }

    /// <summary>
    /// Получение обратной дроби.
    /// </summary>
    public Fraction Reciprocal()
    {
        if (numerator == 0)
            throw new DivideByZeroException("У дроби с нулевым числителем нет обратной дроби!");

        return FromLong(denominator, numerator);
    }

    /// <summary>
    /// Проверка, является ли дробь правильной (|числитель| &lt; |знаменатель|).
    /// </summary>
    public bool IsProper()
    {
        return Math.Abs((long)numerator) < Math.Abs((long)denominator);
    }

    /// <summary>
    /// Проверка, является ли дробь неправильной (|числитель| &gt;= |знаменатель|).
    /// </summary>
    public bool IsImproper()
    {
        return !IsProper();
    }

    // Перегрузка арифметических операторов (+, -, *, /)
    public static Fraction operator +(Fraction a, Fraction b)
    {
        ArgumentNullException.ThrowIfNull(a);
        return a.Add(b);
    }

    public static Fraction operator -(Fraction a, Fraction b)
    {
        ArgumentNullException.ThrowIfNull(a);
        return a.Subtract(b);
    }

    public static Fraction operator -(Fraction a)
    {
        ArgumentNullException.ThrowIfNull(a);
        return FromLong(checked(-(long)a.numerator), a.denominator);
    }

    public static Fraction operator *(Fraction a, Fraction b)
    {
        ArgumentNullException.ThrowIfNull(a);
        return a.Multiply(b);
    }

    public static Fraction operator /(Fraction a, Fraction b)
    {
        ArgumentNullException.ThrowIfNull(a);
        return a.Divide(b);
    }

    // Перегрузка операторов сравнения (==, !=, <, >, <=, >=)
    public static bool operator ==(Fraction? a, Fraction? b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Compare(b) == 0;
    }

    public static bool operator !=(Fraction? a, Fraction? b)
    {
        return !(a == b);
    }

    public static bool operator <(Fraction a, Fraction b)
    {
        ArgumentNullException.ThrowIfNull(a);
        return a.Compare(b) < 0;
    }

    public static bool operator >(Fraction a, Fraction b)
    {
        ArgumentNullException.ThrowIfNull(a);
        return a.Compare(b) > 0;
    }

    public static bool operator <=(Fraction a, Fraction b)
    {
        ArgumentNullException.ThrowIfNull(a);
        return a.Compare(b) <= 0;
    }

    public static bool operator >=(Fraction a, Fraction b)
    {
        ArgumentNullException.ThrowIfNull(a);
        return a.Compare(b) >= 0;
    }

    public bool Equals(Fraction? other)
    {
        if (other is null) return false;
        return Compare(other) == 0;
    }

    public override bool Equals(object? obj)
    {
        return obj is Fraction other && Equals(other);
    }

    public override int GetHashCode()
    {
        Fraction normalized = FromLong(numerator, denominator);
        return HashCode.Combine(normalized.numerator, normalized.denominator);
    }

    /// <summary>
    /// Задача 3. Строковое представление дроби в формате "числитель/знаменатель".
    /// </summary>
    public override string ToString()
    {
        return $"{numerator}/{denominator}";
    }
}
