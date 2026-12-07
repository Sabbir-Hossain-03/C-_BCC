using Classes;
using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        //Math.Round(3.14);
        //Math.Abs(-3.14);
        //Math.Pow(3, 2);
        Message.Hello();
        Message.Waiting();
        Message.Goodbye();

        Console.ReadKey();
    }
    /*
    class Interaction //Class
    {
        void Hello()//Method
        {
            Console.WriteLine("Hello World");
        }
        void Waiting()//Method
        {
            Console.WriteLine("Waiting for user input");
        }
        void Goodbye()//Method
        {
            Console.WriteLine("Goodbye World");
        }
    }
    */
}