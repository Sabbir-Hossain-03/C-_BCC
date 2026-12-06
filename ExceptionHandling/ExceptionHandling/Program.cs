using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        //The try block contains code that may throw an exception.
        //The catch block handles the exception and provides a way to respond to it.
        //The finally block executes alawsys
        try
        {
            double x;
            double y;
            double result;
            Console.Write("Enter the first number: ");
            x = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter the second number: ");
            y = Convert.ToDouble(Console.ReadLine());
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
        //give specific information about the exception
        catch(Exception ex)
        {
            Console.WriteLine("Something went wrong.");
        }

        //finally block laways executes whether an exception is thrown or not.
        //It is used to clean up resources like closing files, releasing memory, etc.
        finally
        {
            Console.WriteLine("Thanks for visiting!");
        }


        Console.ReadKey();
    }
}