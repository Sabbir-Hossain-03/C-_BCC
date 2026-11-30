using System;

public class HelloWorld
{
    //Using Params is better than method overloading,
    //because it allows you to pass a variable number of arguments to a single method.
    //array must be sinle-dimensional and cannot be multidimensional or jagged.
    public static void Main(string[] args)
    {
        double total = CheckOut(3.99, 5.75, 15, 8, 10.25);
        Console.WriteLine(total);
        Console.ReadKey();
    }
    static double CheckOut(params double[] prices)
    {
        double total = 0;
        foreach (double price in prices)
        {
            total += price;
        }
        return total;
    }
}
