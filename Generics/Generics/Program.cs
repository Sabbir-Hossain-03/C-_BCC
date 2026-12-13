using System;
namespace Generics
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] intArray = { 1, 2, 3 };
            double[] doubleArray = { 1.1, 2.2, 3.3 };
            String[] stringArray = { "Hello", "World", "!" };
            Display(intArray);
            Display(doubleArray);
            Display(stringArray);
            Console.ReadKey();
        }
        /*
        public static void Display(int[] array)
        {
            foreach (int element in array)
            {
                Console.Write(element + " ");
            }
            Console.WriteLine();
        }
        public static void Display(double[] array)
        {
            foreach (double element in array)
            {
                Console.Write(element + " ");
            }
            Console.WriteLine();
        }
        */
        //By using Generics we can create a single method that can handle different data types.
        public static void Display<T>(T[] array)
        {
            foreach (T element in array)
            {
                Console.Write(element + " ");
            }
            Console.WriteLine();
        }
    }
}