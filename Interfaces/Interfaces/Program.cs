using System;
namespace Interfaces
{
    class Program
    {
        static void Main(string[] args)
        {
            Rabbit rabbit = new Rabbit();
            Hawk hawk = new Hawk();
            Fish fish = new Fish();
            hawk.Hunt();
            rabbit.Flee();
            fish.Flee();
            fish.Hunt();
            Console.ReadKey();
        }
    }
    interface IPredator
    {
        void Hunt();
    }
    interface IPrey
    {
        void Flee();
    }
    class Rabbit : IPrey
    { 
        public void Flee()
        {
            Console.WriteLine("Rabbit is fleeing!");
        }
    }
    class Hawk : IPredator
    { 
        public void Hunt()
        {
            Console.WriteLine("Hawk is hunting!");
        }
    }

    class Fish : IPrey, IPredator
{ 
        public void Flee()
        {
            Console.WriteLine("Fish is fleeing!");
        }

        public void Hunt()
        {
            Console.WriteLine("Fish is hunting!");
        }
    }
}
