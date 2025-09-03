using System;           //Imports base .Net Classes
using System.Collections.Generic;
using OOP_SOLID_Calculator;       //needed for generic collections like Dictionary<>.

namespace OOP_SOLID_Calculator
{ //container to group classes

    // Interface (Abstraction)
    public interface IOperation
    {
        //Operation name
        string Name { get; }

        double Execute(double a, double b = 0);       // Method to perform the operation
                                                      // b = 0 makes second argument optional (for Square Root)

    }
    // Operation Classes (Each operation class has ONE responsibility → SRP (Single Responsibility Principle))
    // 1) Addition Operation
    public class Addition : IOperation
    {
        public string Name => "Addition";
        public double Execute(double a, double b) => a + b;     //Addition Operation
    }

    // 2) Subtraction Operation
    public class Subtraction : IOperation
    {
        public string Name => "Subtraction";
        public double Execute(double a, double b) => a - b;     //Subtraction Operation
    }

    // 3) Division Operation ????????????????????????????????????????????????????????
    public class Division : IOperation
    {
        public string Name => "Division";
        public double Execute(double a, double b)
        {
            if (b == 0)
                //divide-by-zero handling
                throw new DivideByZeroException("Cannot divide by zero");
            return a / b;
        }
    }

    // 4) Multiplication Operation
    public class Multiplication : IOperation
    {
        public string Name => "Multiplication";
        public double Execute(double a, double b) => a * b;     //Multiplication Operation
    }

    // 5) SquareRoot Operation
    public class SquareRoot : IOperation
    {
        public string Name => "Square Root";
        public double Execute(double a, double b = 0)       //Ignore b just use a
        {
            if (a < 0)
                throw new ArgumentException("Error: Negative number");
            return Math.Sqrt(a);
        }
    }

    // 6) Power Operation
    public class Power : IOperation
    {
        public string Name => "Power";
        public double Execute(double a, double b) => Math.Pow(a, b);    //a^b
    }

    // 7) Modulo Operation
    public class Modulo : IOperation
    {
        public string Name => "Modulo";
        public double Execute(double a, double b)
        {
            if (b == 0)                         // Modulo by zero handling
                throw new DivideByZeroException("Modulo by zero is not allowed");
            return a % b;
        }
    }
}


// Calculator Class (Handles user interaction and depends on IOperation → DIP (Dependency Inversion Principle))
public class Calculator
    {
        private readonly Dictionary<int, IOperation> _operations;  // Menu of operations

        public Calculator()
        {
            // Initialize available operations in a dictionary
            _operations = new Dictionary<int, IOperation>
            {
                { 1, new Addition() },
                { 2, new Subtraction() },
                { 3, new Multiplication() },
                { 4, new Division() },
                { 5, new SquareRoot() },
                { 6, new Power() },
                { 7, new Modulo() }
            };
        }

        // Main program loop
        public void Start()
        {
            while (true)
            {
                Console.WriteLine("\nCalculator");

                // Display all available operations dynamically
                foreach (var op in _operations)
                {
                    Console.WriteLine($"{op.Key}. {op.Value.Name}");
                }

                Console.WriteLine("0. Exit");
                Console.Write("Choose operation: ");

                // Validate menu choice
                if (!int.TryParse(Console.ReadLine(), out int choice) || !_operations.ContainsKey(choice))
                {
                    if (choice == 0) break;              // Exit program
                    Console.WriteLine("Invalid choice, try again.");
                    continue;                            // Restart loop
                }

                // Get the chosen operation
                var operation = _operations[choice];

                // Input numbers
                double a, b = 0;
                Console.Write("Enter first number: ");
                if (!double.TryParse(Console.ReadLine(), out a))
                {
                    Console.WriteLine("Invalid number.");
                    continue;
                }

                // If not SquareRoot, ask for second number
                if (!(operation is SquareRoot))
                {
                    Console.Write("Enter second number: ");
                    if (!double.TryParse(Console.ReadLine(), out b))
                    {
                        Console.WriteLine("Invalid number.");
                        continue;
                    }
                }

                try
                {
                    // Execute operation and display result
                    double result = operation.Execute(a, b);
                    Console.WriteLine($"Result of {operation.Name}: {result}");
                }
                catch (Exception ex)
                {
                    // Handle errors (divide by zero, invalid input, etc.)
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }

    // Program Entry
    class Program
    {
        static void Main(string[] args)
        {
            var calculator = new Calculator(); // Create calculator instance
            calculator.Start();                 // Run calculator menu
        }
    }