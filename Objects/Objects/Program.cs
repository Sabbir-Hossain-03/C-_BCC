using System;
namespace Objects
{
    public class HelloWorld
    {
        public static void Main(string[] args)
        {
            // Class object = new Class();
            Human human1 = new Human();
            Human human2 = new Human();
            human1.Name = "Rick";
            human1.Age = 65;
            human2.Name = "Morty";
            human2.Age = 16;
            human1.Introduce();
            human1.HaveBirthday();
            Console.WriteLine();
            human2.Introduce();
            human2.HaveBirthday();
            Console.ReadKey();
        }
    }
    class Human
    {
        public string Name;// Field
        public int Age;
        public void Introduce()// Method
        {
            Console.WriteLine($"Hello, my name is {Name} and I am {Age} years old.");
        }
        public void HaveBirthday()
        {
            Age++;
            Console.WriteLine($"Happy Birthday! I am now {Age} years old.");
        }
    }
}

