using System;

class Calculator
{
    static void Main(string[] args)
    {
        double num1, num2, result;
        char op;

        Console.Write("Введите первое число: ");
        num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Введите первое число: ");
        num2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Введите операцию (+, -, *, /): ");
        op = Convert.ToChar(Console.ReadLine());

        switch (op)
        {
            case '+':
                result = num1 + num2;
                Console.WriteLine("{0} + {1} = {2}", num1, num2, result);
                break;

            case '-':
                result = num1 - num2;
                Console.WriteLine("{0} - {1} = {2}", num1, num2, result);
                break;

            case '*':
                result = num1 * num2;
                Console.WriteLine("{0} * {1} = {2}", num1, num2, result);
                break;

            case '/':
                if (num2 == 0)
                {
                    Console.WriteLine("Ошибка: Деление на 0");
                }
                else
                {
                    result = num1 / num2;
                    Console.WriteLine("{0} / {1} = {2}", num1, num2, result);
                }
                break;

            default:
                Console.WriteLine("Неверная операция");
                break;
        }
    }
}