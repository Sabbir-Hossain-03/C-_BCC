using System;
namespace MethodOverriding
{
    //method overriding provides a new version of a method inherited from the parent class.
    //Inherited method must be abstract, virtual, or already overriden
    class Program
    {
        static void Main(string[] args)
        {
            Dog dog = new Dog();
            Cat cat = new Cat();
            dog.Sound();
            cat.Sound();
            Console.ReadKey(); 
        }
    }

    //using virtual method in base class to allow derived classes to override the method
    /*
    class Animal
    {
        //only virtual, abstract, or override methods can be overridden in derived classes
        public virtual void Sound()
        {
            Console.WriteLine("Animal makes a sound");
        }
    }
    */

    //using abstract class to make sure that the base class method is overridden in derived classes
    abstract class Animal
    {
        public virtual void Sound()
        {
            Console.WriteLine("Animal makes a sound");
        }
    }
    class Dog : Animal
    {
        //same name same parameter and override keyword is used to override the base class method
        public override void Sound()
        {
            Console.WriteLine("Dog barks");
        }
    }
    class Cat : Animal
    {
        public override void Sound()
        {
            Console.WriteLine("Cat meows");
        }
    }
}