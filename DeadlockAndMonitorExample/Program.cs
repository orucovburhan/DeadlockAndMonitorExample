using System;
using System.Threading;
//Monitor exmaple
// class Program
// {
//     static object lockObject = new object();
//     static int counter = 0;
//
//     static void Increment()
//     {
//         for (int i = 0; i < 5; i++)
//         {
//             Monitor.Enter(lockObject);   // lock edir yeni diger threadlerden elcatanliqi olmur
//             try
//             {
//                 counter++;
//                 Console.WriteLine($"{Thread.CurrentThread.Name} -> {counter}");
//             }
//             finally
//             {
//                 Monitor.Exit(lockObject); // unlock edib yeniden diger threadlere elcatanlig verir
//             }
//             Thread.Sleep(100);
//         }
//     }
//
//     static void Main()
//     {
//         Thread t1 = new Thread(Increment);
//         Thread t2 = new Thread(Increment);
//         t1.Name = "Thread 1";
//         t2.Name = "Thread 2";
//
//         t1.Start();
//         t2.Start();
//
//         t1.Join();
//         t2.Join();
//
//         Console.WriteLine($"Final counter: {counter}");
//     }
// }
//


class Program2
{
    static object lockA = new object();
    static object lockB = new object();

    static void Thread1()
    {
        lock (lockA) 
        {
            Console.WriteLine("Thread1: lockA götürüldü");
            Thread.Sleep(100); 
            
            lock (lockB) 
            {
                Console.WriteLine("Thread1: lockB götürüldü");
            }
        }
    }

    static void Thread2()
    {
        lock (lockB) 
        {
            Console.WriteLine("Thread2: lockB götürüldü");
            Thread.Sleep(100); 
            
            lock (lockA) 
            {
                Console.WriteLine("Thread2: lockA götürüldü");
            }
        }
    }

    static void Main()
    {
        Thread t1 = new Thread(Thread1);
        Thread t2 = new Thread(Thread2);

        t1.Start();
        t2.Start();

        t1.Join();
        t2.Join();

        Console.WriteLine("Program finished.");
    }
}
