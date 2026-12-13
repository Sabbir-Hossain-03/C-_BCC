using System;
namespace GetterSetter
{
    class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car(100);
            //ar.speed = 200; // cannot access private member
            car.Speed = 600;// cannot set speed more than 500
            Console.WriteLine(car.Speed);
            Console.ReadKey();
        }
    }
    class Car
    {
        private int speed;
        public Car(int speed)
        {
            this.speed = speed;
        }
        public int Speed// this is property, speed is private and we cannot access it directly from outside the class
        {
            get { return speed; }//read only
            set //write only
            {
                if (value>500)
                {
                    Console.WriteLine("Speed cannot exceed 500.");
                }
                else
                {
                    speed = value;
                }
            }
        }
    }
}