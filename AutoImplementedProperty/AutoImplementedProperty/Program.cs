using System;
namespace AutoImplementedProperty
{
    class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car(Console.Read(), Console.Read(), int.Parse(Console.Read()));
            Car car2 = new Car("Honda", "Civic", 2019);
            Console.WriteLine(car1.ToString());
            Console.WriteLine(car2.ToString());
        }
    }
    class Car
    {
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public Car(string make, string model, int year)
        {
            Make = make;
            Model = model;
            Year = year;
        }
        public override string ToString()
        {
            return $"This is a {Year} {Make} {Model}";
        }
    }
}
