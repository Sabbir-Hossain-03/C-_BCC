using Classes;
using System;
namespace Classes
{
    class Messages //Class by default is private
    {
        public class HelloWorld
        {
            public static void Main(string[] args)
            {
                //Math.Round(3.14);
                //Math.Abs(-3.14);
                //Math.Pow(3, 2);
                Message.Hello();//from static class
                Message.Waiting();
                Message.Goodbye();
                Interaction interaction = new Interaction();//Object
                interaction.Hello();//from non-static class
                interaction.Waiting();
                interaction.Goodbye();
                Console.ReadKey();
            }
        }
        ///*
        public class Interaction //Class by default is private
        {
            public void Hello()//Method
            {
                Console.WriteLine("Hello World");
            }
            public void Waiting()//Method
            {
                Console.WriteLine("Waiting for user input");
            }
            public void Goodbye()//Method
            {
                Console.WriteLine("Goodbye World");
            }
        }
        //*/
    }
}
