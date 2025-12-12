using System;

namespace BasicCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();
            bool keepRunning = true;

            while (keepRunning)
            {
                try
                {
                    Console.WriteLine("Enter first number:");
                    double a = Convert.ToDouble(Console.ReadLine());

                    Console.WriteLine("Enter operator (+, -, *, /):");
                    string op = Console.ReadLine();

                    Console.WriteLine("Enter second number:");
                    double b = Convert.ToDouble(Console.ReadLine());

                    double result = op switch
                    {
                        "+" => calc.Add(a, b),
                        "-" => calc.Subtract(a, b),
                        "*" => calc.Multiply(a, b),
                        "/" => calc.Divide(a, b),  // Fixed: "Divided" → "Divide"
                        _ => throw new InvalidOperationException("Invalid operator")
                    };

                    Console.WriteLine($"Result: {result}");  // Fixed: $? → $

                    Console.WriteLine("\nCalculate again? (y/n):");
                    string response = Console.ReadLine();
                    if (response?.ToLower() != "y")
                    {
                        keepRunning = false;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid number input. Try again.");
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("Error: Cannot divide by zero.");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred: {ex.Message}");
                }
            }

            Console.WriteLine("Calculator closed. Press any key to exit...");
            Console.ReadKey();
        }
    }

    // You'll also need the Calculator class definition:
    public class Calculator
    {
        public double Add(double a, double b) => a + b;
        public double Subtract(double a, double b) => a - b;
        public double Multiply(double a, double b) => a * b;
        public double Divide(double a, double b)
        {
            if (b == 0) throw new DivideByZeroException();
            return a / b;
        }
    }
}