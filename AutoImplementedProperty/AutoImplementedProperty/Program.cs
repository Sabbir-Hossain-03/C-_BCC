using System;
namespace AutoImplementedProperty
{
    class Program
    {
        static void Main(string[] args)
        {
            //use input to create a car object
            Car car1 = new Car(Console.ReadLine(), Console.ReadLine(), int.Parse(Console.ReadLine()));
            Car car2 = new Car("Honda", "Civic", 2019);
            Console.WriteLine(car1.ToString());
            Console.WriteLine(car2.ToString());
            Console.ReadKey();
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
