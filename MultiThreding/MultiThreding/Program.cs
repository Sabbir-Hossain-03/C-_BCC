// Thread is execution path of a program.
//We can use multiple threads to execute multiple tasks simultaneously.

using System;
namespace MultiThreading
{
    class Program
    {
        static void Main(string[] args)
        {
            Thread mainThread = Thread.CurrentThread;
            mainThread.Name = "Main Thread";
            
            //CountDown();
            //CountUp();

            Thread thread1 = new Thread(() => CountDown("Timer #1"));
            Thread thread2 = new Thread(() => CountUp("Timer #2"));

            thread1.Start();
            thread2.Start();

            Console.WriteLine(mainThread.Name + " finished.");

            Console.ReadKey();
        } 
        public static void CountDown(String name)
        {
            for (int i = 10; i >= 1; i--)
            {
                Console.WriteLine("Timer #1 :" + i + " second");
                Thread.Sleep(1000);
            }
            Console.WriteLine("Countdown finished.");
        }
        public static void CountUp(String name)
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine("Timer #2 :" + i + " second");
                Thread.Sleep(1000);
            }
            Console.WriteLine("Countup finished.");
        }
    }
}