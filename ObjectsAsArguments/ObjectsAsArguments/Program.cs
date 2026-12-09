using System;
namespace ObjectsAsArguments
{
    class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car("Corvette", "Red");
            ChangeColor(car1, "Blue");
            Console.WriteLine(car1.color + " " + car1.model);
            Console.ReadKey();
        }
        public static void ChangeColor(Car car, String newColor)
        {
            car.color = newColor;
        }
    }
    class Car
    {
        public String model;
        public String color;
        public Car(String model, String color)
        {
            this.model = model;
            this.color = color;
        }
    }

}