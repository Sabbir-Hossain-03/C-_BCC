using System;
using System.Threading.Channels;
namespace Inheritance
{
    class Program
    {
        public static void Main(string[] args)
        {
            Car car = new Car();
            Bicycle bicycle = new Bicycle();
            Boat boat = new Boat();

            car.userInput();
            bicycle.userInput();
            boat.userInput();

            car.go();
            bicycle.go();
            boat.go();

            Console.ReadKey();
        }
    }
    class Vehicle
    {
        public int speed = 0;
        public void go()             
        {
            Console.WriteLine("The vehicle is moving at " + speed + " mph.");
        }
    }
    class Car : Vehicle
    {
        public void userInput()
        {
            Console.Write("Enter the speed of the car: ");
            speed = Convert.ToInt32(Console.ReadLine());
        }
        public int wheels = 4;  
    }
    class Bicycle : Vehicle
    {
        public void userInput()
        {
            Console.Write("Enter the speed of the bicycle: ");
            speed = Convert.ToInt32(Console.ReadLine());
        }
        public int wheels = 4;  
    }
    class Boat : Vehicle
    {
        public void userInput()
        {
            Console.Write("Enter the speed of the boat: ");
            speed = Convert.ToInt32(Console.ReadLine());
        }
        public int wheels = 4;  
    }
    
}