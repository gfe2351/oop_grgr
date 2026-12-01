using System;
using System.Globalization;

namespace ComplexCalculator;

/// <summary>
/// Задача 1. Класс комплексного числа z = a + bi.
/// </summary>
public class ComplexNumber : IEquatable<ComplexNumber>
{
    private const double Epsilon = 1e-9;

    // Задачи 2 и 3. Поля для действительной и мнимой частей.
    private double real;
    private double imaginary;

    // Задача 5. Свойства Real и Imaginary.
    public double Real
    {
        get => real;
        set
        {
            ValidateFinite(value, nameof(Real));
            real = NormalizeZero(value);
        }
    }

    public double Imaginary
    {
        get => imaginary;
        set
        {
            ValidateFinite(value, nameof(Imaginary));
            imaginary = NormalizeZero(value);
        }
    }

    /// <summary>
    /// Задача 4. Конструктор с двумя параметрами.
    /// </summary>
    public ComplexNumber(double real, double imaginary)
    {
        ValidateFinite(real, nameof(real));
        ValidateFinite(imaginary, nameof(imaginary));

        this.real = NormalizeZero(real);
        this.imaginary = NormalizeZero(imaginary);
    }

    private static void ValidateFinite(double value, string paramName)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
            throw new ArgumentException("Значение должно быть конечным действительным числом.", paramName);
    }

    private static double NormalizeZero(double value)
    {
        return Math.Abs(value) < 1e-15 ? 0.0 : value;
    }

    public bool IsZero()
    {
        return Math.Abs(real) < Epsilon && Math.Abs(imaginary) < Epsilon;
    }

    /// <summary>
    /// Задача 6. Вывод комплексного числа в консоль.
    /// </summary>
    public void Display()
    {
        Console.WriteLine(ToString());
    }

    /// <summary>
    /// Задача 7. Сложение двух комплексных чисел: (a+bi) + (c+di) = (a+c) + (b+d)i.
    /// </summary>
    public ComplexNumber Add(ComplexNumber other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return new ComplexNumber(
            real + other.real,
            imaginary + other.imaginary
        );
    }

    /// <summary>
    /// Задача 8. Вычитание двух комплексных чисел: (a+bi) - (c+di) = (a-c) + (b-d)i.
    /// </summary>
    public ComplexNumber Subtract(ComplexNumber other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return new ComplexNumber(
            real - other.real,
            imaginary - other.imaginary
        );
    }

    /// <summary>
    /// Задача 9. Умножение двух комплексных чисел: (a+bi)(c+di) = (ac-bd) + (ad+bc)i.
    /// </summary>
    public ComplexNumber Multiply(ComplexNumber other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return new ComplexNumber(
            real * other.real - imaginary * other.imaginary,
            real * other.imaginary + imaginary * other.real
        );
    }

    /// <summary>
    /// Задачи 10 и 11. Деление двух комплексных чисел с проверкой деления на комплексный ноль.
    /// </summary>
    public ComplexNumber Divide(ComplexNumber other)
    {
        ArgumentNullException.ThrowIfNull(other);

        double denominator = other.real * other.real + other.imaginary * other.imaginary;
        if (denominator == 0 || double.IsNaN(denominator))
            throw new DivideByZeroException("Деление на комплексный ноль невозможно!");

        double resReal = (real * other.real + imaginary * other.imaginary) / denominator;
        double resImag = (imaginary * other.real - real * other.imaginary) / denominator;

        if (double.IsInfinity(resReal) || double.IsInfinity(resImag) || double.IsNaN(resReal) || double.IsNaN(resImag))
            throw new OverflowException("Результат деления вышел за пределы допустимых значений.");

        return new ComplexNumber(resReal, resImag);
    }

    /// <summary>
    /// Задача 12. Получение противоположного комплексного числа: -z = -a - bi.
    /// </summary>
    public ComplexNumber GetOpposite()
    {
        return new ComplexNumber(-real, -imaginary);
    }

    /// <summary>
    /// Задача 13. Вычисление модуля комплексного числа: |z| = sqrt(a^2 + b^2).
    /// </summary>
    public double GetModule()
    {
        return Math.Sqrt(real * real + imaginary * imaginary);
    }

    /// <summary>
    /// Задача 14. Вычисление аргумента комплексного числа в радианах: arg(z) = atan2(b, a).
    /// </summary>
    public double GetArgument()
    {
        if (real == 0 && imaginary == 0)
            throw new InvalidOperationException("Аргумент для комплексного нуля (0 + 0i) не определён!");

        return Math.Atan2(imaginary, real);
    }

    /// <summary>
    /// Вычисление аргумента комплексного числа в градусах.
    /// </summary>
    public double GetArgumentDegrees()
    {
        return GetArgument() * (180.0 / Math.PI);
    }

    /// <summary>
    /// Задача 15. Получение сопряжённого комплексного числа: z̄ = a - bi.
    /// </summary>
    public ComplexNumber GetConjugate()
    {
        return new ComplexNumber(real, -imaginary);
    }

    /// <summary>
    /// Задача 16. Возведение комплексного числа в квадрат: z^2.
    /// </summary>
    public ComplexNumber Square()
    {
        return Multiply(this);
    }

    /// <summary>
    /// Задача 17. Возведение комплексного числа в целую степень: z^n.
    /// </summary>
    public ComplexNumber Power(int exponent)
    {
        if (exponent == 0)
        {
            return new ComplexNumber(1, 0);
        }

        ComplexNumber baseNum = this;
        long exp = exponent;

        if (exp < 0)
        {
            if (real == 0 && imaginary == 0)
                throw new DivideByZeroException("Невозможно возвести комплексный ноль в отрицательную степень!");

            baseNum = new ComplexNumber(1, 0).Divide(this);
            exp = -exp;
        }

        ComplexNumber result = new ComplexNumber(1, 0);
        ComplexNumber current = baseNum;

        while (exp > 0)
        {
            if ((exp & 1) == 1)
            {
                result = result.Multiply(current);
            }

            exp >>= 1;
            if (exp > 0)
            {
                current = current.Multiply(current);
            }
        }

        return result;
    }

    /// <summary>
    /// Задача 18. Проверка равенства двух комплексных чисел.
    /// </summary>
    public bool Equals(ComplexNumber? other)
    {
        if (other is null) return false;
        return Math.Abs(real - other.real) < Epsilon &&
               Math.Abs(imaginary - other.imaginary) < Epsilon;
    }

    public override bool Equals(object? obj)
    {
        return obj is ComplexNumber other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Math.Round(real, 9), Math.Round(imaginary, 9));
    }

    // Задачи 19–24. Перегрузка операторов +, -, *, /, ==, !=.
    public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
    {
        ArgumentNullException.ThrowIfNull(a);
        return a.Add(b);
    }

    public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b)
    {
        ArgumentNullException.ThrowIfNull(a);
        return a.Subtract(b);
    }

    public static ComplexNumber operator -(ComplexNumber a)
    {
        ArgumentNullException.ThrowIfNull(a);
        return a.GetOpposite();
    }

    public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)
    {
        ArgumentNullException.ThrowIfNull(a);
        return a.Multiply(b);
    }

    public static ComplexNumber operator /(ComplexNumber a, ComplexNumber b)
    {
        ArgumentNullException.ThrowIfNull(a);
        return a.Divide(b);
    }

    public static bool operator ==(ComplexNumber? a, ComplexNumber? b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Equals(b);
    }

    public static bool operator !=(ComplexNumber? a, ComplexNumber? b)
    {
        return !(a == b);
    }

    private static string FormatPart(double value)
    {
        double rounded = Math.Round(value, 6);
        if (rounded == 0) rounded = 0;
        return rounded.ToString("0.######", CultureInfo.InvariantCulture);
    }

    public override string ToString()
    {
        double im = Math.Round(imaginary, 6);
        string sign = im >= 0 ? "+" : "-";
        return $"{FormatPart(real)} {sign} {FormatPart(Math.Abs(imaginary))}i";
    }
}
