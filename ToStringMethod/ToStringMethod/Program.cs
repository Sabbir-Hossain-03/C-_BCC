using System;
namespace ToStringMethod
{
    class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car("Toyota", "Camry", 2020, "Blue");
            Car car2 = new Car("Honda", "Civic", 2019, "Red");
            //Console.WriteLine($"This is a {car.Year} {car.Make} {car.Model}");
            Console.WriteLine(car1.ToString());
            Console.WriteLine(car2.ToString());
            Console.ReadKey();
        }
    }
    class Car
    {
        public string Make;
        public string Model;
        public int Year;
        public String Color;
        public Car(string make, string model, int year, string color)
        {
            Make = make;
            Model = model;
            Year = year;
            Color = color;
        }
        public override string ToString()
        {
            return $"This is a {Year} {Make} {Model}";
        }
    }
}
