using System;
namespace ObjectsAsArguments
{
    class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car("Corvette", "Red");
            //ChangeColor(car1, "Blue");
            Car car2 = Copy(car1);
            Console.WriteLine(car1.color + " " + car1.model);
            Console.WriteLine(car2.color + " " + car2.model);
            Console.ReadKey();
        }
        /*
        public static void ChangeColor(Car car, String newColor)
        {
            car.color = newColor;
        }
        */
        public static Car Copy(Car car)
        {
            return new Car(car.model, car.color);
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