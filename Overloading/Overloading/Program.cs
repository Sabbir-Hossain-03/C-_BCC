using System;

public class HelloWorld
{
    //Method Overloading
    //Methods with the same name but different parameters
    public static void Main(string[] args)
    {
        Console.Write("Do you want to multiply two numbers?(Y/N): ");
        string response = Console.ReadLine().ToUpper();
        if (response == "Y")
        {
            Console.Write("Enter the first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter the second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());
            double result = Multiply(num1, num2);
            Console.WriteLine($"The result of multiplying {num1} and {num2} is: {result}");
        }
        else if (response == "N")
        {
            Console.Write("Do you want to multiply three numbers?(Y/N): ");
            string response2 = Console.ReadLine().ToUpper();
            if (response2 == "Y")
            {
                Console.Write("Enter the first number: ");
                double num1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Enter the second number: ");
                double num2 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Enter the third number: ");
                double num3 = Convert.ToDouble(Console.ReadLine());
                double result = Multiply(num1, num2, num3);
                Console.WriteLine($"The result of multiplying {num1}, {num2}, and {num3} is: {result}");
            }
        }
        Console.ReadKey();
    }
    static double Multiply(double a, double b)
    {
        return a * b;
    }
    static double Multiply(double a, double b, double c)
    {
        return (a * b * c);
    }
}