using System;
namespace Polymorphism
{
    class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car();
            Bicycle bicycle = new Bicycle();
            Boat boat = new Boat();
            Vehicle[] vehicles = new Vehicle[] { car, bicycle, boat };
            foreach(Vehicle vehicle in vehicles)
            {
                vehicle.Start();
            }
            Console.ReadKey();
        }
    }
    class Vehicle
    {
        public virtual void Start()
        {
            
        }
    }
    class Car : Vehicle
    {
        public override void Start()
        {
            Console.WriteLine("Car is starting");
        }
    }
    class Bicycle : Vehicle
    {
        public override void Start()
        {
            Console.WriteLine("Bicycle is starting");
        }
    }
    class Boat : Vehicle
    {
        public override void Start()
        {
            Console.WriteLine("Boat is starting");
        }
    }

}