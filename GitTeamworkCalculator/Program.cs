
using System;

namespace GitTeamworkCalculator
{
    internal class Program
    {
        static double A = 0;
        static double B = 0;

        static void Main(string[] args)
        {
            int choice = -1;

            while (choice != 0)
            {
                Console.WriteLine("\n=== КАЛЬКУЛЯТОР ===");
                Console.WriteLine("1. Ввести A");
                Console.WriteLine("2. Ввести B");
                Console.WriteLine("3. Сложение");
                Console.WriteLine("4. Вычитание");
                Console.WriteLine("5. Умножение");
                Console.WriteLine("6. Деление");
                Console.WriteLine("0. Выход");

                Console.Write("Выберите пункт: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        InputA();
                        break;

                    case 2:
                        InputB();
                        break;

                    case 3:
                        Addition();
                        break;

                    case 4:
                        Subtraction();
                        break;

                    case 5:
                        Multiplication();
                        break;

                    case 6:
                        Division();
                        break;

                    case 0:
                        Console.WriteLine("Выход из программы.");
                        break;

                    default:
                        Console.WriteLine("Неверный пункт!");
                        break;
                }
            }
        }

        static void InputA()
        {
            Console.Write("Введите A: ");

            while (!double.TryParse(Console.ReadLine(), out A))
            {
                Console.Write("Ошибка! Введите число A: ");
            }
        }

        static void InputB()
        {
            Console.Write("Введите B: ");

            while (!double.TryParse(Console.ReadLine(), out B))
            {
                Console.Write("Ошибка! Введите число B: ");
            }
        }

        static void Addition()
        {
            Console.WriteLine("Результат: " + (A + B));
        }

        static void Subtraction()
        {
            Console.WriteLine("Результат вычитания: " + (A - B));
        }

        static void Multiplication()
        {
            Console.WriteLine("Результат умножения: " + (A * B));
        }

        static void Division()
        {
            if (B != 0)
                Console.WriteLine("Результат деления: " + (A / B));
            else
                Console.WriteLine("Ошибка! На ноль делить нельзя!");
        }
    }
}
