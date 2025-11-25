using System;

class Calculator
{
    static void Main(string[] args)
    {
        bool keepRunning = true;

        while (keepRunning)
        {
            Console.Clear();
            Console.WriteLine("=== Simple C# Calculator ===");
            Console.WriteLine();

            double num1 = GetNumber("Enter the first number: ");
            double num2 = GetNumber("Enter the second number: ");

            Console.WriteLine();
            Console.WriteLine("Choose an operation:");
            Console.WriteLine("1 - Addition (+)");
            Console.WriteLine("2 - Subtraction (-)");
            Console.WriteLine("3 - Multiplication (*)");
            Console.WriteLine("4 - Division (/)");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();
            double result = 0;
            bool validOperation = true;

            switch (choice)
            {
                case "1":
                    result = num1 + num2;
                    break;

                case "2":
                    result = num1 - num2;
                    break;

                case "3":
                    result = num1 * num2;
                    break;

                case "4":
                    if (num2 == 0)
                    {
                        Console.WriteLine("Error: Cannot divide by zero!");
                        validOperation = false;
                    }
                    else
                    {
                        result = num1 / num2;
                    }
                    break;

                default:
                    Console.WriteLine("Invalid operation selected!");
                    validOperation = false;
                    break;
            }

            if (validOperation)
            {
                Console.WriteLine($"\nResult: {result}");
            }

            Console.WriteLine("\nWould you like to perform another calculation? (y/n)");
            string again = Console.ReadLine().ToLower();
            keepRunning = (again == "y");
        }

        Console.WriteLine("\nThank you for using the calculator!");
    }

    static double GetNumber(string prompt)
    {
        double number;
        Console.Write(prompt);

        while (!double.TryParse(Console.ReadLine(), out number))
        {
            Console.Write("Invalid input. Please enter a valid number: ");
        }

        return number;
    }
}