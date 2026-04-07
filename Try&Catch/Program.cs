using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.WriteLine("Enter a number to divide 100 by:");
            int num = int.Parse(Console.ReadLine());

            int result = 100 / num;
            Console.WriteLine($"Result: {result}");
        }
        catch (DivideByZeroException ex)
        {
            // This runs only if the user enters 0
            Console.WriteLine("Error: You cannot divide by zero.");
        }
        catch (FormatException ex)
        {
            // This runs only if the user enters text instead of a number
            Console.WriteLine("Error: Please enter a valid numeric integer.");
        }
        catch (Exception ex)
        {
            // This is a generic catch-all for any other unexpected errors
            Console.WriteLine($"An unexpected error occurred: {ex.Message}");
        }

        Console.WriteLine("Program continues execution...");
    }
}
