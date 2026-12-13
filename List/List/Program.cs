using System;
namespace List
{
    class Program
    {
        static void Main(string[] args)
        {
            //String[] foods = { "Pizza", "Burger", "Pasta", "Salad", "Sushi" };
            /*
            String[] foods = new String[3];
            foods[0] = "Pizza";
            foods[1] = "Burger";
            foods[2] = "Pasta";
            foods[3] = "Salad";// array is not dynamic, size is fixed, so this will throw an error
            */

            List<String> foods = new List<String>();
            //foods.Add("Soda");
            foods.Add("Pizza");
            foods.Add("Burger");
            foods.Add("Pasta");
            foods.Add("Soda");
            //foods.Remove("Soda");
            //foods.Insert(3, "Salad");// existing items will be shifted to the right not will be replaced
            //Console.WriteLine(foods.Count);
            //Console.WriteLine(foods.IndexOf("Soda"));
            //Console.WriteLine(foods.LastIndexOf("Soda"));
            //Console.WriteLine(foods.Contains("Soda"));
            //foods.Sort();
            //foods.Reverse();
            //foods.Clear();

            String[] foodArray = foods.ToArray(); // List to Array
            foreach (String food in foodArray)
            {
                Console.WriteLine(food);
            }
            Console.ReadKey();
        }
    }
}
