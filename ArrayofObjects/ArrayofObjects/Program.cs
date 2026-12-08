using System;
namespace ArrayofObjects
{
    class Program
    {
        static void Main(string[] args)
        {
            //same way as instantiate an object, instantiate an array of object
            //type will be the class name and the size will be the number of objects we want to store

            /*
            Car[] garage = new Car[3];
            Car car1 = new Car("BMW");
            Car car2 = new Car("Audi");
            Car car3 = new Car("Mercedes");
            garage[0] = car1;
            garage[1] = car2;
            garage[2] = car3;
            */

            Car[] garage = { new Car("BMW"), new Car("Audi"), new Car("Mercedes") };
            foreach(Car car in garage)
            {
                Console.WriteLine(car.model);
            }
            Console.ReadKey();
        }
        class Car
        {
            public String model;
            public Car(String model)
            {
                this.model = model;
            }
        }
    }

}
