using System.Reflection.Metadata;

try
{
    int x = int.Parse(Console.ReadLine());
    int y = Convert.ToInt32(Console.ReadLine());
    int res = x / y;
    Console.WriteLine($"Результат: {res}");
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}
catch (FormatException ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}
finally
{
    Console.WriteLine("Продолжение...");
}
Console.WriteLine($"Конец программы");
#pragma warning disable
try
{
    Console.Write("Введите первое число: ");
    double num1 = double.Parse(Console.ReadLine());
    Console.Write("Введите второе число: ");
    double num2 = double.Parse(Console.ReadLine());
    Console.Write("Введите операцию (+, -, *, /): ");
    string oper = Console.ReadLine();
    double result5 = 0;
    switch (oper)
    {
        case "+":
            result5 = num1 + num2;
            break;
        case "-":
            result5 = num1 - num2;
            break;
        case "*":
            result5 = num1 * num2;
            break;
        case "/":
            result5 = num1 / num2;
            if (num2 == 0)
                throw new DivideByZeroException("Делить на ноль нельзя!");
            break;
        default:
            Console.WriteLine("Неизвестная операция");
            break;
    }
}
catch (FormatException ex)
{
    Console.WriteLine($"{ex.Message}");
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"{ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"{ex.Message}");
}
finally
{
    Console.WriteLine("Работа калькулятора завершена");
}

int number = 12;
Console.WriteLine(number.ToString());
Console.WriteLine(number.GetType());
bool test = true;
Console.WriteLine(test.ToString());
DateTime now = DateTime.Now;
Console.WriteLine(now.ToString());
object me = new();
Console.WriteLine(me.ToString());

int age = int.Parse("12");
Console.WriteLine(age);
DateTime birthday = DateTime.Parse("8 May 2007");
Console.WriteLine(birthday);
Console.WriteLine($"{birthday:D}");

string input = Console.ReadLine();
if (int.TryParse(input, out int result))
{
    Console.WriteLine(result);
}
else
{
    Console.WriteLine("Некорректный результат");
}

checked
{
    byte num = byte.MaxValue - 1;
    Console.WriteLine(num);
    num++;
    Console.WriteLine(num);
    num++;
    Console.WriteLine(num);
}

double Add(double a, double b)
{
    return a * b;
}
double a = 4.5;
double b = 2.5;
Console.WriteLine(Add(a, b));

Console.Write("Введите сумму: ");
string? amount = Console.ReadLine();
try
{
    decimal amountValue = decimal.Parse(amount);
}
catch (FormatException) when (amount.Contains("$"))
{
    Console.WriteLine("В суммах нельзя использовать знак доллара!");
}
catch (FormatException)
{
    Console.WriteLine("Суммы должны содержать только цифры!");
}