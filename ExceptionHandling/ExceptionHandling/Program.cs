using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        try
        {
            int x;
            int y;
            double result;
            Console.Write("Enter the first number: ");
            x = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter the second number: ");
            y = Convert.ToInt32(Console.ReadLine());
            result = x / y;
            Console.WriteLine("Result: " + result);
        }
        catch (FormatException ex)
        {
            Console.WriteLine("Enter only numeric values.");
        }
        catch(DivideByZeroException ex)
        {
            Console.WriteLine("Error: Division by zero is not allowed.");
        }
        //catch (Exception ex)  does catch all exceptions but dos not 
        // give specific information about the exception

        Console.ReadKey();
    }
}