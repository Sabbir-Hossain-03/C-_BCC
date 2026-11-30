using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        Console.Write("Enter the first number: ");
        double a = Convert.ToDouble(Console.ReadLine());
        Console.Write("Enter the second number: ");
        double b = Convert.ToDouble(Console.ReadLine());
        double result = Multiply(a, b);
        Console.WriteLine("The product is: " + result);
        Console.ReadKey();
    }
    static double Multiply (double a, double b)
    {
        return a * b;
    }
}