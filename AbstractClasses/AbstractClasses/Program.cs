// Online C# compiler (editor) for free
// Write and run C# online using this editor.

using System;
namespace AbstractClasses
{
    public class HelloWorld
    {
        public static void Main(string[] args)
        {
            Car car = new Car();
            Bicycle bicycle = new Bicycle();
            Boat boat = new Boat();

            car.go();
            Console.WriteLine($"{car.maxSpeed} mph");

            bicycle.go();
            Console.WriteLine($"{bicycle.maxSpeed} mph");

            boat.go();
            Console.WriteLine($"{boat.maxSpeed} mph");

            Console.ReadKey();
        }
    }
    // Abstract class can't be instantiated, but it can be inherited.
    abstract class Vehicle
    {
        public int speed = 0;
        public void go()
        {
            Console.Write("This is moving at ");
        }
    }
    class Car : Vehicle
    {
        public int wheels = 4;
        public int maxSpeed = 300;
    }
    class Bicycle : Vehicle
    {
        public int wheels = 4;
        public int maxSpeed = 50;
    }
    class Boat : Vehicle
    {
        public int wheels = 4;
        public int maxSpeed = 100;
    }
}