using System;
namespace StaticModifier
{
    class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car("Mustang");
            //only class can access static variable object cant access static variable
            Console.WriteLine($"Position of {car1.model} is: {Car.numberOfCars}");
            Car car2 = new Car("Camaro");
            //model is not static so we can access it with object but numberOfCars is static so we can access it with class name
            Console.WriteLine($"Position of {car2.model} is: {Car.numberOfCars}");

            Console.ReadKey();
        }
    }
    class Car
    {
        public String model;
        public static int numberOfCars;
        public Car(String model)
        {
            this.model = model;
            numberOfCars++;
        }
    }
}
