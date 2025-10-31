using System;
using System.Threading;

namespace Tale
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Thread threadA = new Thread(MyThreadClass.Thread1);
            Thread threadB = new Thread(MyThreadClass.Thread2);
            Thread threadC = new Thread(MyThreadClass.Thread1);
            Thread threadD = new Thread(MyThreadClass.Thread2);
            Thread threadE = new Thread(MyThreadClass.Thread1);

            threadA.Name = "Thread A";
            threadB.Name = "Thread B";
            threadC.Name = "Thread C";
            threadD.Name = "Thread D";
            threadE.Name = "Thread E";

            threadA.Priority = ThreadPriority.Highest;
            threadB.Priority = ThreadPriority.Normal;
            threadC.Priority = ThreadPriority.AboveNormal;
            threadD.Priority = ThreadPriority.BelowNormal;
            threadE.Priority = ThreadPriority.AboveNormal;

            threadA.Start();
            threadB.Start();
            threadC.Start();
            threadD.Start();
            threadE.Start();

            threadC.Join();
            Console.WriteLine("\nNatapos agad and ThreadC");

            try
            {
                Console.WriteLine("\nattempting to restart ThreadC...");
                threadC.Start();
            }
            catch (ThreadStateException ex)
            {
                Console.WriteLine($"\nException: {ex.Message}\n");
            }

            threadA.Join();
            threadB.Join();
            threadD.Join();
            threadE.Join();

            Console.WriteLine("\nKatapusan.");
        }
    }
    public class MyThreadClass
    {
        public static void Thread1()
        {
            for (int i = 1; i <= 2; i++)
            {
                Thread thread = Thread.CurrentThread;
                Console.WriteLine("Name of Thread: " + thread.Name + " = " + i);
                Thread.Sleep(500); 
            }
        }

        public static void Thread2()
        {
            for (int i = 1; i <= 6; i++)
            {
                Thread thread = Thread.CurrentThread;
                Console.WriteLine("Name of Thread: " + thread.Name + " = " + i);
                Thread.Sleep(1500);
            }
        }
    }

    
}