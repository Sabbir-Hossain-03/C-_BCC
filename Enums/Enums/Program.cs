//enum is a special "class" that represents a group of constants (unchangeable/read-only variables).
using Microsoft.Win32.SafeHandles;
using System;
namespace Enums
{
    class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine(Planets.Earth + " number is: " + (int)Planets.Earth);
            //Console.WriteLine((int)Planets.Venus + " is the number for Venus.");
            
            /*String name = Planets.Earth.ToString();
            int Radius = (int)PlanetRadius.Earth;
            Console.WriteLine("Planet: " + name);
            Console.WriteLine("Radius: " + Radius);
            */
            int radius = (int)PlanetRadius.Earth;
            double volume = Volume((Planets)radius);
            Console.WriteLine("Planet: " + Planets.Earth);
            Console.WriteLine("Radius: " + radius + " km");
            Console.WriteLine("Volume: " + volume + " km^3");
            Console.ReadKey();
        }
        public static double Volume(Planets radius)
        {
            double volume = (4.0 / 3.0) * Math.PI * Math.Pow((int)radius, 3);
            return volume;

        }
    }
    enum Planets
    {
        Mercury = 1,
        Venus = 2,
        Earth = 3,
        Mars = 4,
        Jupiter = 5,
        Saturn = 6,
        Uranus = 7,
        Neptune = 8
    }
    enum PlanetRadius
    {
        Mercury = 2439,
        Venus = 6051,
        Earth = 6371,
        Mars = 3389,
        Jupiter = 69911,
        Saturn = 58232,
        Uranus = 25362,
        Neptune = 24622
    }
}
