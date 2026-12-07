using System;
namespace OverloadedConstructors
{
    class Program
    {
        //Multiple constructors in same class is called overloaded constructors
        //with different parameters
        static void Main(string[] args)
        {
            Pizza pizza1 = new Pizza("Thin Crust", "Tomato", "Mozzarella", "Pepperoni");
            Pizza pizza2 = new Pizza("Thick Crust", "Alfredo", "Cheddar");
            Pizza pizza3 = new Pizza("Stuffed Crust", "BBQ");
            
            pizza1.DisplayPizza();
            Console.WriteLine();
            pizza2.DisplayPizza();
            Console.WriteLine();
            pizza3.DisplayPizza();

            Console.ReadKey();
        }
    }
    class Pizza
    { 
        public String bread;
        public String sauce;
        public String cheese;
        public String toppings;
        public Pizza(String bread, String sauce, String cheese, String toppings)
        {
            this.bread = bread;
            this.sauce = sauce;
            this.cheese = cheese;
            this.toppings = toppings;
        }
        public Pizza(String bread, String sauce, String cheese)
        {
            this.bread = bread;
            this.sauce = sauce;
            this.cheese = cheese;
        }
        public Pizza(String bread, String sauce)
        {
            this.bread = bread;
            this.sauce = sauce;
        }
        public void DisplayPizza()
        {
            Console.WriteLine("Bread: " + bread);
            Console.WriteLine("Sauce: " + sauce);
            if (cheese != null)
            {
                Console.WriteLine("Cheese: " + cheese);
            }
            else
            {
                Console.WriteLine("Cheese: None");
            }   
            if (toppings != null)
            {
                Console.WriteLine("Toppings: " + toppings);

            }
            else
            {
                Console.WriteLine("Toppings: None");
            }
        }

    }
}
