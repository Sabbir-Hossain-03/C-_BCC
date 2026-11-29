//performs a section of code when it is called
//let reuse code

using System;

public class Methods
{
    public static void Main(string[] args)
    {
        String name = "John";
        int age = 30;
        singBirthdaySOng(name, age);
        singBirthdaySOng(name, age);
        Console.ReadKey();
    }

    //matches the parameters
    //datatype and order must be the same

    static void singBirthdaySOng(String birthdayBoy, int yearsOld)
    {
        
        Console.WriteLine("Happy Birthday to you");
        Console.WriteLine("Happy Birthday to you");
        Console.WriteLine($"Happy Birthday dear {birthdayBoy}.");
        Console.WriteLine($"Happy Birthday to you {birthdayBoy}.");
        Console.WriteLine($"You are now {yearsOld}.");
        Console.WriteLine();
    }
}

