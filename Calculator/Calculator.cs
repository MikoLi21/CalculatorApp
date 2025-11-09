using System;
namespace CalculatorApp
{

    public class Calculator
    {
        private double A;
        private double B;
        private char Operation;

        public Calculator(double a, double b, char operation)
        {
            A = a;
            B = b;
            Operation = operation;
        }

        
        public double Execute()
        {
            return Operation switch
            {
                '+' => Add(),
                '-' => Subtract(),
                '*' => Multiply(),
                '/' => Divide(),
                _ => throw new ArgumentException($"Unsupported operation: {Operation}")
            };
        }

        
        private double Add() => A + B;

        private double Subtract() => A - B;

        private double Multiply() => A * B;

        private double Divide()
        {
            if (B == 0)
                throw new DivideByZeroException("Cannot divide by zero");
            return A / B;
        }

    }
}