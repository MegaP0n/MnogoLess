using System.Drawing;

internal class Program
{
    private static void Main(string[] args)

    {
        /*//var thread = Thread.CurrentThread;

        //Console.ForegroundColor = ConsoleColor.Green;

        //Console.WriteLine($"Name {thread.Name}");
        //Console.WriteLine($"Id {thread.ManagedThreadId}");
        //Console.WriteLine($"HashCode {thread.GetHashCode}");
        //Console.WriteLine($"Priority {thread.Priority}");
        //Console.WriteLine($"IsBackground {thread.IsBackground}");
        //Console.WriteLine();

        //var threadStart = new ThreadStart(Method);
        //var newThread = new Thread(threadStart);
        //newThread.Start();

        //thread.Priority = ThreadPriority.Lowest;
        //newThread.Priority = ThreadPriority.Highest;

        //for (int i = 0; i < 100; i++)
        //{
        //    Console.WriteLine($"iteration:\t{i}\tThread:\t{Thread.CurrentThread.ManagedThreadId}");
        //}
        //Console.ReadLine();

        var threadStart = new ParameterizedThreadStart(ParamMethod);
        var threads = new List<Thread>();
        for (int i = 20; i < 50; i++)
        {
            var newThread = new Thread(threadStart);
            threads.Add(newThread);
        }

        for (int i = 20; i < 50; i++)
        {
            threads[i].Start(0);
        }
        Console.WriteLine("Новые потоки запущены");
        for (int i = 20; i < 50; i++)
        {
            threads[i].Join();
        }
        
        Console.WriteLine("Новые потоки завершены");*/

        //var sum = 0;
        //Task1,2,3
        
        Console.WriteLine("Наберите начало диапазона");
        var start = int.Parse(Console.ReadLine());
        Console.WriteLine("Наберите конец диапазона");
        var end = int.Parse(Console.ReadLine());
        Console.WriteLine();

        var newThread = new Thread(() =>
        { 
            for (int i = start; i <= end; i++)
            {
                Console.WriteLine(i);
            }
        });

        newThread.Start();

        newThread.Join();
    }

    static void Method()
    {
        Console.WriteLine(Thread.CurrentThread.IsBackground);
        for (int i = 0; i< 100; i++)
        {
            Console.WriteLine($"iteration:\t{i}\tThread:\t{Thread.CurrentThread.ManagedThreadId}");
        }
    }

    static void ParamMethod(object? param)
    {
        
        var id = (int)param!;
        for (int i = 20; i < 50; i++)
        {
            Console.WriteLine($"iteration:\t{i}\tId:{id} Thread: {Thread.CurrentThread.ManagedThreadId}");
        }
    }
}