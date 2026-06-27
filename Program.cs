using System;

public class Program
{
    /*
        This is a simple calculator program that allows the user to perform
         basic arithmetic operations (addition, subtraction, multiplication, and division) on two numbers.
         The program includes error handling for invalid input and division by zero, and it prompts the user
         to continue or exit after each calculation.
    */
    public static void Main()
    {
        var calculator = new Calculator();
        do
        {
            Console.Clear();
            Console.WriteLine("------------------");
            Console.WriteLine("Calculator Program");
            Console.WriteLine("------------------");

            try
            {
                SetCalculatorNumbers(calculator);

                PrintOptions();
                calculator.Operand = Console.ReadLine();

                calculator.Prosses();
                Console.WriteLine(calculator);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }


            Console.WriteLine("Would you like to continue? (Y: Yes / N: No)");
        } while (Console.ReadLine().ToUpper() == "Y");

        Console.WriteLine("Goodbye!");
    }

    static public void SetCalculatorNumbers(Calculator calculator)
    {
        Console.WriteLine("Enter the first number:");
        calculator.FirstNumber = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter the second number:");
        calculator.SecondNumber = Convert.ToDouble(Console.ReadLine());
    }

    static public void PrintOptions()
    {
        Console.WriteLine("Choose your option:");
        Console.WriteLine("\t+ : Add");
        Console.WriteLine("\t- : Subtract");
        Console.WriteLine("\t+ : Multiply");
        Console.WriteLine("\t+ : Divide");
        Console.Write("Enter an option: ");
    }
}
