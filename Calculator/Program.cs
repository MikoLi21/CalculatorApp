using System;

namespace CalculatorApp
{
    public class Program
    {
        public static void Main()
        {
            Calculator c1 = new Calculator(10, 5, '+');
            Calculator c2 = new Calculator(10, 5, '-');
            Calculator c3 = new Calculator(10, 5, '*');
            Calculator c4 = new Calculator(10, 5, '/');
            Calculator c5 = new Calculator(3, 10, '-');
            Calculator c6 = new Calculator(-8, 2, '/');

            Console.WriteLine($"10 + 5 = {c1.Execute()}");
            Console.WriteLine($"10 - 5 = {c2.Execute()}");
            Console.WriteLine($"10 * 5 = {c3.Execute()}");
            Console.WriteLine($"10 / 5 = {c4.Execute()}");
            Console.WriteLine($"3 - 10 = {c5.Execute()}");
            Console.WriteLine($"-8 / 2 = {c6.Execute()}");
        }
    }
}