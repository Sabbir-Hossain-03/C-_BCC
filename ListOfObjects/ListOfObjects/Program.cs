using System;
namespace ListOfObjects
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Person> playes = new List<Person>();
            //Person player1 = new Person("Mark");
            //Person player2 = new Person("John");
            //Person player3 = new Person("Jane");

            playes.Add(new Person("Mark"));
            playes.Add(new Person("John"));
            playes.Add(new Person("Jane"));

            foreach (Person player in playes)
            {
                Console.WriteLine(player);
            }

            Console.ReadKey();
        }
    }
    class Person
    {
        public String name;
        public Person(String name)
        {
            this.name = name;
        }
        public override string ToString()
        {
            return name;
        }
    }
}
