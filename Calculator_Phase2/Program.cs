/*******************************************************************
* Name: Letti DiazdeLeon
* Date: June 24, 2026
* Assignment: SDC220L Course Project - Phase 2
*
* Main application (program) class.
* In this application we will demonstrate a console calculator
* with a menu system that supports add, subtract, multiply, and
* divide operations and continues until the user chooses to quit.
*/
using System;

namespace SDC220L_Calculator
{
    class Display
    {
        private const string Divider = "============================================================";

        public static void PrintHeader()
        {
            Console.WriteLine(Divider);
            Console.WriteLine("  SDC220L Console Calculator  |  Phase 2  |  Letti DiazdeLeon");
            Console.WriteLine(Divider);
        }

        public static void PrintWelcome()
        {
            Console.WriteLine();
            Console.WriteLine("  Welcome! This calculator supports the following operations:");
            Console.WriteLine("  Add, Subtract, Multiply, and Divide.");
            Console.WriteLine("  Results are displayed to at least 2 decimal places.");
            Console.WriteLine("  Type QUIT or select Q to exit at any time.");
            Console.WriteLine(Divider);
            Console.WriteLine();
        }

        public static void PrintMenu()
        {
            Console.WriteLine("  Select an operation:");
            Console.WriteLine("  1. Add");
            Console.WriteLine("  2. Subtract");
            Console.WriteLine("  3. Multiply");
            Console.WriteLine("  4. Divide");
            Console.WriteLine("  Q. Quit");
            Console.Write("\n  Enter your choice: ");
        }

        public static void PrintResult(double a, string op, double b, double result)
        {
            Console.WriteLine();
            Console.WriteLine($"  Result:  {a:F2} {op} {b:F2} = {result:F2}");
            Console.WriteLine();
        }

        public static void PrintError(string message)
        {
            Console.WriteLine();
            Console.WriteLine($"  ERROR: {message}");
            Console.WriteLine();
        }

        public static void PrintClosing()
        {
            Console.WriteLine();
            Console.WriteLine(Divider);
            Console.WriteLine("  Thank you for using the SDC220L Console Calculator!");
            Console.WriteLine("  Goodbye, and happy calculating!");
            Console.WriteLine(Divider);
        }
    }

    class InputHandler
    {
        public static string GetMenuSelection()
        {
            string input = Console.ReadLine()?.Trim().ToUpper() ?? "";
            return input;
        }

        public static bool GetDouble(string prompt, out double value)
        {
            value = 0.0;
            while (true)
            {
                Console.Write($"  {prompt}: ");
                string input = Console.ReadLine()?.Trim() ?? "";
                if (input.ToUpper() == "QUIT" || input.ToUpper() == "Q")
                    return false;
                if (double.TryParse(input, out value))
                    return true;
                Display.PrintError("Please enter a valid number. Try again.");
            }
        }
    }

    class Calculator
    {
        public static double Add(double a, double b) => a + b;
        public static double Subtract(double a, double b) => a - b;
        public static double Multiply(double a, double b) => a * b;

        public static bool Divide(double a, double b, out double result)
        {
            result = 0;
            if (b == 0)
                return false;
            result = a / b;
            return true;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Display.PrintHeader();
            Display.PrintWelcome();

            bool running = true;
            while (running)
            {
                Display.PrintMenu();
                string choice = InputHandler.GetMenuSelection();

                if (choice == "Q" || choice == "QUIT")
                {
                    running = false;
                    break;
                }

                if (choice != "1" && choice != "2" && choice != "3" && choice != "4")
                {
                    Display.PrintError("Invalid selection. Please choose 1, 2, 3, 4, or Q.");
                    continue;
                }

                if (!InputHandler.GetDouble("Enter first number", out double num1))
                {
                    running = false;
                    break;
                }

                if (!InputHandler.GetDouble("Enter second number", out double num2))
                {
                    running = false;
                    break;
                }

                switch (choice)
                {
                    case "1":
                        Display.PrintResult(num1, "+", num2, Calculator.Add(num1, num2));
                        break;
                    case "2":
                        Display.PrintResult(num1, "-", num2, Calculator.Subtract(num1, num2));
                        break;
                    case "3":
                        Display.PrintResult(num1, "*", num2, Calculator.Multiply(num1, num2));
                        break;
                    case "4":
                        if (!Calculator.Divide(num1, num2, out double result))
                            Display.PrintError("Division by zero is not allowed.");
                        else
                            Display.PrintResult(num1, "/", num2, result);
                        break;
                }
            }

            Display.PrintClosing();
        }
    }
}