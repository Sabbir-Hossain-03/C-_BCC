// Constructors can assign arguments(values) to the fields when an object is created
using System;
namespace Constructors
{
    class Program
    {
        static void Main(string[] args)
        {
            //Person person1 = new Person("John", 30);
            //Person person2 = new Person("Jane", 25);
            //person1.eat();
            //person1.sleep();
            //person2.eat();
            //person2.sleep();

            Cars car1 = new Cars("Ford", "Mustang", 2020, "Red");//arguments(values)
            car1.Drive();
            Cars car2 = new Cars("Chevrolet", "Corvette", 2021, "Blue");//arguments(values)
            car2.Drive();

            Console.ReadKey();
        }
    }
    class Cars
    {
        public string Make;
        public string Model;
        public int Year;
        public String Color;

        // Constructors can assign arguments(values) to the fields when an object is created
        public Cars(string make, string model, int year, string color)
        {
            this.Make = make;
            this.Model = model;
            this.Year = year;
            this.Color = color;
        }
        public void Drive()
        {
            Console.WriteLine($"Sabbir drives {Make} {Model} {Year} in {Color}");
        }
    }
    /*
    class Person
    {
        public string Name;
        public int Age;
        public Person(string name, int age)
        {
            this.Name = name;
            this.Age = age;
        }
        public void eat()
        {
            Console.WriteLine($"{Name} is eating.");
        }
        public void sleep()
        {
            Console.WriteLine($"{Name} is sleeping.");
        }
    }
    */
}
