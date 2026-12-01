using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ComplexCalculator;

class Program
{
    private static readonly List<string> History = new();

    static void Main()
    {
        try
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
        }
        catch
        {
            // Игнорируем, если потоки консоли перенаправлены
        }

        bool continueRunning = true;

        while (continueRunning)
        {
            PrintHeader();
            PrintMenu();

            int? choice = ReadMenuChoice(0, 12);
            if (choice is null)
                break;

            Console.WriteLine();

            switch (choice.Value)
            {
                case 1:
                    HandleBinaryOperation("Сложение", "+", (a, b) => a + b);
                    break;
                case 2:
                    HandleBinaryOperation("Вычитание", "-", (a, b) => a - b);
                    break;
                case 3:
                    HandleBinaryOperation("Умножение", "*", (a, b) => a * b);
                    break;
                case 4:
                    HandleBinaryOperation("Деление", "/", (a, b) => a / b);
                    break;
                case 5:
                    HandleOpposite();
                    break;
                case 6:
                    HandleModule();
                    break;
                case 7:
                    HandleArgument();
                    break;
                case 8:
                    HandleConjugate();
                    break;
                case 9:
                    HandleSquare();
                    break;
                case 10:
                    HandlePower();
                    break;
                case 11:
                    HandleEquality();
                    break;
                case 12:
                    HandleHistory();
                    break;
                case 0:
                    Console.WriteLine("Работа программы завершена. До свидания!");
                    return;
            }

            Console.WriteLine();
            continueRunning = AskContinue();
            Console.WriteLine();
        }
    }

    private static void PrintHeader()
    {
        Console.WriteLine("================================");
        Console.WriteLine("     КОМПЛЕКСНЫЙ КАЛЬКУЛЯТОР");
        Console.WriteLine("================================");
        Console.WriteLine();
    }

    private static void PrintMenu()
    {
        Console.WriteLine("ВЫБЕРИТЕ ОПЕРАЦИЮ:");
        Console.WriteLine("1. Сложение (+)");
        Console.WriteLine("2. Вычитание (-)");
        Console.WriteLine("3. Умножение (*)");
        Console.WriteLine("4. Деление (/)");
        Console.WriteLine("5. Противоположное число (-z)");
        Console.WriteLine("6. Модуль числа (|z|)");
        Console.WriteLine("7. Аргумент числа (arg(z))");
        Console.WriteLine("8. Сопряжённое число");
        Console.WriteLine("9. Возведение в квадрат (z^2)");
        Console.WriteLine("10. Возведение в степень (z^n)");
        Console.WriteLine("11. Проверка равенства (==, !=)");
        Console.WriteLine("12. История операций");
        Console.WriteLine("0. Выход");
        Console.WriteLine();
    }

    private static void HandleBinaryOperation(
        string operationName,
        string symbol,
        Func<ComplexNumber, ComplexNumber, ComplexNumber> operation)
    {
        Console.WriteLine($"--- {operationName} ---");
        ComplexNumber? z1 = ReadComplexNumber("Первое число:");
        if (z1 is null) return;

        Console.WriteLine();
        ComplexNumber? z2 = ReadComplexNumber("Второе число:");
        if (z2 is null) return;

        try
        {
            ComplexNumber result = operation(z1, z2);
            string expr = $"({z1}) {symbol} ({z2})";

            Console.WriteLine();
            Console.WriteLine("Результат:");
            Console.WriteLine(expr);
            Console.Write("= ");
            result.Display();

            AddToHistory($"{expr} = {result}");
        }
        catch (Exception ex) when (ex is DivideByZeroException or OverflowException or ArgumentException)
        {
            Console.WriteLine();
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    private static void HandleOpposite()
    {
        Console.WriteLine("--- Противоположное число ---");
        ComplexNumber? z = ReadComplexNumber("Введите комплексное число:");
        if (z is null) return;

        ComplexNumber result = -z;
        string record = $"-({z}) = {result}";

        Console.WriteLine();
        Console.WriteLine("Результат:");
        Console.WriteLine(record);

        AddToHistory($"Противоположное: {record}");
    }

    private static void HandleModule()
    {
        Console.WriteLine("--- Модуль комплексного числа ---");
        ComplexNumber? z = ReadComplexNumber("Введите комплексное число:");
        if (z is null) return;

        double module = z.GetModule();
        string formatted = FormatDouble(module);
        string record = $"|{z}| = {formatted}";

        Console.WriteLine();
        Console.WriteLine("Результат:");
        Console.WriteLine(record);

        AddToHistory($"Модуль: {record}");
    }

    private static void HandleArgument()
    {
        Console.WriteLine("--- Аргумент комплексного числа ---");
        ComplexNumber? z = ReadComplexNumber("Введите комплексное число:");
        if (z is null) return;

        try
        {
            double radians = z.GetArgument();
            double degrees = z.GetArgumentDegrees();
            string record = $"arg({z}) = {FormatDouble(radians)} рад ({FormatDouble(degrees)}°)";

            Console.WriteLine();
            Console.WriteLine("Результат:");
            Console.WriteLine(record);

            AddToHistory($"Аргумент: {record}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine();
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    private static void HandleConjugate()
    {
        Console.WriteLine("--- Сопряжённое число ---");
        ComplexNumber? z = ReadComplexNumber("Введите комплексное число:");
        if (z is null) return;

        ComplexNumber result = z.GetConjugate();
        string record = $"Сопряжённое к ({z}) = {result}";

        Console.WriteLine();
        Console.WriteLine("Результат:");
        Console.WriteLine(record);

        AddToHistory(record);
    }

    private static void HandleSquare()
    {
        Console.WriteLine("--- Возведение в квадрат ---");
        ComplexNumber? z = ReadComplexNumber("Введите комплексное число:");
        if (z is null) return;

        try
        {
            ComplexNumber result = z.Square();
            string record = $"({z})^2 = {result}";

            Console.WriteLine();
            Console.WriteLine("Результат:");
            Console.WriteLine(record);

            AddToHistory($"Квадрат: {record}");
        }
        catch (Exception ex) when (ex is OverflowException or ArgumentException)
        {
            Console.WriteLine();
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    private static void HandlePower()
    {
        Console.WriteLine("--- Возведение в степень ---");
        ComplexNumber? z = ReadComplexNumber("Введите комплексное число:");
        if (z is null) return;

        Console.WriteLine();
        int? exponent = ReadInt("Введите показатель степени (целое число): ");
        if (exponent is null) return;

        try
        {
            ComplexNumber result = z.Power(exponent.Value);
            string record = $"({z})^{exponent.Value} = {result}";

            Console.WriteLine();
            Console.WriteLine("Результат:");
            Console.WriteLine(record);

            AddToHistory($"Степень: {record}");
        }
        catch (Exception ex) when (ex is DivideByZeroException or OverflowException or ArgumentException)
        {
            Console.WriteLine();
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    private static void HandleEquality()
    {
        Console.WriteLine("--- Проверка равенства ---");
        ComplexNumber? z1 = ReadComplexNumber("Первое число:");
        if (z1 is null) return;

        Console.WriteLine();
        ComplexNumber? z2 = ReadComplexNumber("Второе число:");
        if (z2 is null) return;

        bool equal = z1 == z2;
        bool notEqual = z1 != z2;
        string symbol = equal ? "==" : "!=";
        string record = $"({z1}) {symbol} ({z2})";

        Console.WriteLine();
        Console.WriteLine("Результат:");
        Console.WriteLine(record);
        Console.WriteLine($"Равенство (==): {(equal ? "Да (числа равны)" : "Нет")}");
        Console.WriteLine($"Неравенство (!=): {(notEqual ? "Да (числа не равны)" : "Нет")}");

        AddToHistory($"Сравнение: {record}");
    }

    private static void HandleHistory()
    {
        Console.WriteLine("--- История операций ---");

        if (History.Count == 0)
        {
            Console.WriteLine("История пока пуста.");
            return;
        }

        for (int i = 0; i < History.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {History[i]}");
        }

        Console.WriteLine();
        Console.Write("Очистить историю? (Да / Нет): ");
        string? answer = Console.ReadLine()?.Trim().ToLowerInvariant();
        if (answer is "да" or "д" or "yes" or "y")
        {
            History.Clear();
            Console.WriteLine("История операций очищена.");
        }
    }

    private static ComplexNumber? ReadComplexNumber(string title)
    {
        Console.WriteLine(title);

        double? real = ReadDouble("Real (действительная часть): ");
        if (real is null) return null;

        double? imaginary = ReadDouble("Imaginary (мнимая часть): ");
        if (imaginary is null) return null;

        return new ComplexNumber(real.Value, imaginary.Value);
    }

    private static double? ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null) return null;

            string normalized = input.Trim().Replace(',', '.');
            if (double.TryParse(
                    normalized,
                    NumberStyles.Float | NumberStyles.AllowLeadingSign,
                    CultureInfo.InvariantCulture,
                    out double value) &&
                !double.IsNaN(value) &&
                !double.IsInfinity(value))
            {
                return value;
            }

            Console.WriteLine("Ошибка ввода! Введите корректное вещественное число (например: 3, -2.5 или 4,5).");
        }
    }

    private static int? ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null) return null;

            if (int.TryParse(input.Trim(), out int value))
            {
                return value;
            }

            Console.WriteLine("Ошибка ввода! Введите корректное целое число.");
        }
    }

    private static int? ReadMenuChoice(int min, int max)
    {
        while (true)
        {
            Console.Write("Ваш выбор: ");
            string? input = Console.ReadLine();
            if (input is null) return null;

            if (int.TryParse(input.Trim(), out int choice) && choice >= min && choice <= max)
            {
                return choice;
            }

            Console.WriteLine($"Ошибка ввода! Выберите пункт меню от {min} до {max}.");
        }
    }

    private static bool AskContinue()
    {
        while (true)
        {
            Console.Write("Продолжить работу? (Да / Нет): ");
            string? input = Console.ReadLine();
            if (input is null) return false;

            string normalized = input.Trim().ToLowerInvariant();
            if (normalized is "да" or "д" or "yes" or "y" or "1")
                return true;

            if (normalized is "нет" or "н" or "no" or "n" or "0")
                return false;

            Console.WriteLine("Пожалуйста, введите «Да» или «Нет».");
        }
    }

    private static string FormatDouble(double value)
    {
        double rounded = Math.Round(value, 6);
        if (rounded == 0) rounded = 0;
        return rounded.ToString("0.######", CultureInfo.InvariantCulture);
    }

    private static void AddToHistory(string entry)
    {
        string timestamp = DateTime.Now.ToString("HH:mm:ss");
        History.Add($"[{timestamp}] {entry}");
    }
}
