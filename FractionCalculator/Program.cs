using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace FractionCalculator;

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
            // Игнорируем, если консоль перенаправлена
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
                    HandleComparison();
                    break;
                case 6:
                    HandleSimplify();
                    break;
                case 7:
                    HandleToMixedNumber();
                    break;
                case 8:
                    HandleToDecimal();
                    break;
                case 9:
                    HandlePower();
                    break;
                case 10:
                    HandleReciprocal();
                    break;
                case 11:
                    HandleProperCheck();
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
        Console.WriteLine("       КАЛЬКУЛЯТОР ДРОБЕЙ");
        Console.WriteLine("================================");
        Console.WriteLine();
    }

    private static void PrintMenu()
    {
        Console.WriteLine("Выберите операцию:");
        Console.WriteLine("1. Сложение (+)");
        Console.WriteLine("2. Вычитание (-)");
        Console.WriteLine("3. Умножение (*)");
        Console.WriteLine("4. Деление (/)");
        Console.WriteLine("5. Сравнение (==, !=, <, >)");
        Console.WriteLine("6. Сокращение дроби");
        Console.WriteLine("7. Преобразование в смешанное число");
        Console.WriteLine("8. Преобразование в десятичную дробь");
        Console.WriteLine("9. Возведение дроби в степень");
        Console.WriteLine("10. Получение обратной дроби");
        Console.WriteLine("11. Проверка правильной / неправильной дроби");
        Console.WriteLine("12. История вычислений");
        Console.WriteLine("0. Выход");
        Console.WriteLine();
    }

    private static void HandleBinaryOperation(
        string operationName,
        string symbol,
        Func<Fraction, Fraction, Fraction> operation)
    {
        Console.WriteLine($"--- {operationName} ---");
        Fraction? f1 = ReadFraction("Введите первую дробь:");
        if (f1 is null) return;

        Console.WriteLine();
        Fraction? f2 = ReadFraction("Введите вторую дробь:");
        if (f2 is null) return;

        try
        {
            Fraction result = operation(f1, f2);
            string expression = $"{f1} {symbol} {f2} = {result}";

            Console.WriteLine();
            Console.WriteLine("Результат:");
            Console.WriteLine(expression);
            PrintExtraRepresentations(result);

            AddToHistory(expression + $" (десятичная: {FormatDecimal(result)})");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine();
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
        catch (OverflowException ex)
        {
            Console.WriteLine();
            Console.WriteLine($"Ошибка переполнения: {ex.Message}");
        }
    }

    private static void HandleComparison()
    {
        Console.WriteLine("--- Сравнение дробей ---");
        Fraction? f1 = ReadFraction("Введите первую дробь:");
        if (f1 is null) return;

        Console.WriteLine();
        Fraction? f2 = ReadFraction("Введите вторую дробь:");
        if (f2 is null) return;

        int cmp = f1.Compare(f2);
        string relation = cmp switch
        {
            < 0 => "<",
            > 0 => ">",
            _ => "="
        };

        bool areEqual = f1 == f2;
        bool areNotEqual = f1 != f2;

        string record = $"{f1} {relation} {f2}";

        Console.WriteLine();
        Console.WriteLine("Результат:");
        Console.WriteLine(record);
        Console.WriteLine($"Равенство (==): {(areEqual ? "Да (дроби равны)" : "Нет")}");
        Console.WriteLine($"Неравенство (!=): {(areNotEqual ? "Да (дроби не равны)" : "Нет")}");
        Console.WriteLine($"Десятичные значения: {f1} = {FormatDecimal(f1)}, {f2} = {FormatDecimal(f2)}");

        AddToHistory($"Сравнение: {record}");
    }

    private static void HandleSimplify()
    {
        Console.WriteLine("--- Сокращение дроби ---");
        Fraction? fraction = ReadFraction("Введите дробь:", autoSimplify: false);
        if (fraction is null) return;

        string before = fraction.ToString();

        try
        {
            fraction.Simplify();
            string after = fraction.ToString();
            string record = $"{before} = {after}";

            Console.WriteLine();
            Console.WriteLine("Результат:");
            Console.WriteLine(record);
            PrintExtraRepresentations(fraction);

            AddToHistory($"Сокращение: {record}");
        }
        catch (OverflowException ex)
        {
            Console.WriteLine();
            Console.WriteLine($"Ошибка переполнения: {ex.Message}");
        }
    }

    private static void HandleToMixedNumber()
    {
        Console.WriteLine("--- Преобразование в смешанное число ---");
        Fraction? fraction = ReadFraction("Введите дробь:");
        if (fraction is null) return;

        string mixed = fraction.ToMixedNumber();
        string record = $"{fraction} = {mixed}";

        Console.WriteLine();
        Console.WriteLine("Результат:");
        Console.WriteLine(record);
        Console.WriteLine($"Десятичная дробь: {FormatDecimal(fraction)}");

        AddToHistory($"Смешанное число: {record}");
    }

    private static void HandleToDecimal()
    {
        Console.WriteLine("--- Преобразование в десятичную дробь ---");
        Fraction? fraction = ReadFraction("Введите дробь:");
        if (fraction is null) return;

        string decimalText = FormatDecimal(fraction);
        string record = $"{fraction} = {decimalText}";

        Console.WriteLine();
        Console.WriteLine("Результат:");
        Console.WriteLine(record);

        AddToHistory($"Десятичная дробь: {record}");
    }

    private static void HandlePower()
    {
        Console.WriteLine("--- Возведение дроби в степень ---");
        Fraction? fraction = ReadFraction("Введите дробь:");
        if (fraction is null) return;

        Console.WriteLine();
        int? exponent = ReadInt("Введите показатель степени (целое число): ");
        if (exponent is null) return;

        try
        {
            Fraction result = fraction.Power(exponent.Value);
            string record = $"({fraction})^{exponent.Value} = {result}";

            Console.WriteLine();
            Console.WriteLine("Результат:");
            Console.WriteLine(record);
            PrintExtraRepresentations(result);

            AddToHistory($"Степень: {record}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine();
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
        catch (OverflowException ex)
        {
            Console.WriteLine();
            Console.WriteLine($"Ошибка переполнения: {ex.Message}");
        }
    }

    private static void HandleReciprocal()
    {
        Console.WriteLine("--- Получение обратной дроби ---");
        Fraction? fraction = ReadFraction("Введите дробь:");
        if (fraction is null) return;

        try
        {
            Fraction result = fraction.Reciprocal();
            string record = $"Обратная к {fraction} = {result}";

            Console.WriteLine();
            Console.WriteLine("Результат:");
            Console.WriteLine(record);
            PrintExtraRepresentations(result);

            AddToHistory(record);
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine();
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
        catch (OverflowException ex)
        {
            Console.WriteLine();
            Console.WriteLine($"Ошибка переполнения: {ex.Message}");
        }
    }

    private static void HandleProperCheck()
    {
        Console.WriteLine("--- Проверка правильной / неправильной дроби ---");
        Fraction? fraction = ReadFraction("Введите дробь:", autoSimplify: false);
        if (fraction is null) return;

        bool isProper = fraction.IsProper();
        string typeText = isProper ? "правильная дробь" : "неправильная дробь";
        string record = $"{fraction} — {typeText}";

        Console.WriteLine();
        Console.WriteLine("Результат:");
        Console.WriteLine(record);

        if (fraction.IsImproper())
        {
            Console.WriteLine($"Смешанное число: {fraction.ToMixedNumber()}");
        }
        Console.WriteLine($"Десятичная дробь: {FormatDecimal(fraction)}");

        AddToHistory($"Проверка типа: {record}");
    }

    private static void HandleHistory()
    {
        Console.WriteLine("--- История вычислений ---");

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
            Console.WriteLine("История вычислений очищена.");
        }
    }

    private static void PrintExtraRepresentations(Fraction fraction)
    {
        if (fraction.IsImproper())
        {
            Console.WriteLine($"Смешанное число: {fraction.ToMixedNumber()}");
        }
        Console.WriteLine($"Десятичная дробь: {FormatDecimal(fraction)}");
    }

    private static string FormatDecimal(Fraction fraction)
    {
        return Math.Round(fraction.ToDecimal(), 6)
            .ToString("0.######", CultureInfo.InvariantCulture);
    }

    private static void AddToHistory(string entry)
    {
        string timestamp = DateTime.Now.ToString("HH:mm:ss");
        History.Add($"[{timestamp}] {entry}");
    }

    private static Fraction? ReadFraction(string title, bool autoSimplify = true)
    {
        Console.WriteLine(title);

        while (true)
        {
            int? numerator = ReadInt("Числитель: ");
            if (numerator is null) return null;

            int? denominator = ReadNonZeroInt("Знаменатель: ");
            if (denominator is null) return null;

            try
            {
                return new Fraction(numerator.Value, denominator.Value, autoSimplify);
            }
            catch (Exception ex) when (ex is ArgumentException or OverflowException)
            {
                Console.WriteLine($"Ошибка: {ex.Message} Попробуйте ввести дробь заново.");
            }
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

    private static int? ReadNonZeroInt(string prompt)
    {
        while (true)
        {
            int? value = ReadInt(prompt);
            if (value is null) return null;

            if (value.Value == 0)
            {
                Console.WriteLine("Ошибка: знаменатель не может быть равен нулю! Повторите ввод.");
                continue;
            }

            return value.Value;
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
}
