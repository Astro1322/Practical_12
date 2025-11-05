using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App12_1
{
    internal class Program
    {
        static void Main()
        {
            int numOne;
            int numTwo;
            while (true)
            {
                Console.Write("Введите первое число: ");
                if (int.TryParse(Console.ReadLine(), out numOne)) { break; }
                else
                {
                    Console.WriteLine("Введено неверное значение!");
                }
            }
            while (true)
            {
                Console.Write("Введите второе число: ");
                if (int.TryParse(Console.ReadLine(), out numTwo)) { break; }
                else
                {
                    Console.WriteLine("Введено неверное значение!");
                }
            }
            Calculator.Addition(numOne, numTwo);
            Calculator.Subtraction(numOne, numTwo);
            Calculator.Multiplication(numOne, numTwo);
            Calculator.Division(numOne, numTwo);
            Console.ReadKey();
        }
    }
    class Calculator
    {
        public static void Addition(int numberOne, int numberTwo)
        {
            int finalNumber;
            finalNumber = numberOne + numberTwo;
            Console.WriteLine($"Сумма: { finalNumber}");
        }
        public static void Subtraction(int numberOne, int numberTwo)
        {
            int finalNumber;
            finalNumber = numberOne - numberTwo;
            Console.WriteLine($"Разность: {finalNumber}");
        }
        public static void Multiplication(int numberOne, int numberTwo)
        {
            int finalNumber;
            finalNumber = numberOne * numberTwo;
            Console.WriteLine($"Произведение: {finalNumber}");
        }
        public static void Division(double numberOne, double numberTwo)
        {
            double finalNumber;
            if ( numberTwo == 0 ) 
            {
                Console.WriteLine("Ошибка вычислений! Деление на 0 невозможно");
            }
            else
            {
                finalNumber = Math.Round(numberOne / numberTwo,2);
                Console.WriteLine($"Частное: {finalNumber}");
            }
        }
    }
}
