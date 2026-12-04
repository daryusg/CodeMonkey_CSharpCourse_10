namespace Multithreading
{
    //Multithreading

    //Note: Unity has a Job system to handle multithreading. see Code Monkey's: Learn Unity DOTS course 

    internal class Program
    {
        private static readonly int iMaxLoop = 10;

        private static int resourceAmount_WithoutLock;
        private static int resourceAmount_WithLock;
        private static readonly object resourceLock = new object();

        static void Main(string[] args)
        {
            //-------------------------------------------------------------------------------------------------
            bool doThreadPoolExample = true;
            if (doThreadPoolExample)
            {
                //QueueUserWorkItem is a method that allows you to queue a method for execution on a thread pool thread.
                //The method you want to execute must match the WaitCallback delegate signature, which takes an object parameter and returns void.
                //In this case, we are using a lambda expression to define the method inline.
                using (CountdownEvent countdown = new(iMaxLoop)) //from chatgpt
                {
                    for (int i = 0; i < iMaxLoop; i++)
                    {
                        int threadNumber = i; // Capture the current value of i (otherwise only 10 (the last i value) is printed in the method)
                        ThreadPool.QueueUserWorkItem(state =>
                        {
                            try
                            {
                                DoWork(threadNumber);
                            }
                            finally
                            {
                                countdown.Signal(); //from chatgpt
                            }
                        });
                    }
                    countdown.Wait(); //from chatgpt
                }
                //Wait for user input before exiting
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
            //-------------------------------------------------------------------------------------------------
            bool doDeadLockDemo = false;
            if (doDeadLockDemo)
            {
                DeadLockExample();
            }
            //-------------------------------------------------------------------------------------------------
            bool doThreadArrayDemo = false;
            if (doThreadArrayDemo)
            {
                Thread[] threadArray_WithoutLock = new Thread[10];
                Thread[] threadArray_WithLock = new Thread[10];

                //create 10 WithoutLock threads to add resources
                for (int i = 0; i < threadArray_WithoutLock.Length; i++)
                {
                    int threadNumber = i; // Capture the current value of i (otherwise only 10 (the last i value) is printed in the method)
                    threadArray_WithoutLock[i] = new Thread(() => AddResources_WithoutLock(threadNumber));
                }

                //start all WithoutLock threads
                for (int i = 0; i < threadArray_WithoutLock.Length; i++)
                    threadArray_WithoutLock[i].Start();

                //wait for all WithoutLock threads to finish
                for (int i = 0; i < threadArray_WithoutLock.Length; i++)
                    threadArray_WithoutLock[i].Join();

                //create 10 WithLock threads to add resources
                for (int i = 0; i < threadArray_WithLock.Length; i++)
                {
                    int threadNumber = i; // // Capture the current value of i (otherwise only 10 (the last i value) is printed in the method)
                    threadArray_WithLock[i] = new Thread(() => AddResources_WithLock(threadNumber));
                }

                //start all WithLock threads
                for (int i = 0; i < threadArray_WithLock.Length; i++)
                    threadArray_WithLock[i].Start();

                //wait for all WithLock threads to finish
                for (int i = 0; i < threadArray_WithLock.Length; i++)
                    threadArray_WithLock[i].Join();
                //Note: interestingly, if i combine the WithLock and WithoutLock loops (into the same for loop), it will not work as expected. they'll both be 10000, but if i separate them into 2 loops, it will work as expected. i guess the threads are not being scheduled properly when they are in the same loop.
                Console.WriteLine($"Resource amount (without lock): {resourceAmount_WithoutLock}");
                Console.WriteLine($"Resource amount (with lock): {resourceAmount_WithLock}");
            }
            //-------------------------------------------------------------------------------------------------
            bool doWorkerThreadDemo = false;
            if (doWorkerThreadDemo)
            {
                //Thread workerThread = new Thread(CalculatePathFinding); //why did he use below instead of this?
                /*
                chatgpt:
                The Thread constructor accepts a delegate of type ThreadStart, which has this signature: public delegate void ThreadStart();
                Your method matches that signature exactly:
                - Returns void.
                - Accepts no parameters.
                Therefore, C# can automatically convert the method group AddResources_WithoutLock into a ThreadStart delegate.
                */

                Thread workerThread = new Thread(new ThreadStart(CalculatePathFinding));
                workerThread.Start();

                Console.WriteLine("Main thread is doing other work...");

                for (int i = 0; i < iMaxLoop; i++)
                {
                    Console.WriteLine($"Main thread work. Step {i + 1}:{iMaxLoop}...");
                    Thread.Sleep(600); // Simulate work
                }

                workerThread.Join(); // Wait for the worker thread to finish

                Console.WriteLine("Main thread done!");
            }
            //-------------------------------------------------------------------------------------------------
        }

        private static void CalculatePathFinding()
        {
            Console.WriteLine("Calculating pathfinding...");
            for (int i = 0; i < iMaxLoop; i++)
            {
                Console.WriteLine($"Calculating pathfinding work. Step {i + 1}:{iMaxLoop}...");
                Thread.Sleep(600); // Simulate work
            }
            Console.WriteLine("Pathfinding done!");
        }

        private static void AddResources_WithoutLock(int count)
        {
            Console.WriteLine($"AddResources_WithoutLock {count}...");
            for (int i = 0; i < 10000; i++)
            {
                int tmpResourceAmount = resourceAmount_WithoutLock;
                tmpResourceAmount++;
                resourceAmount_WithoutLock = tmpResourceAmount;
            }
        }

        private static void AddResources_WithLock(int count)
        {
            Console.WriteLine($"AddResources_WithLock {count}...");
            for (int i = 0; i < 10000; i++)
            {
                lock (resourceLock)
                {
                    int tmpResourceAmount = resourceAmount_WithLock;
                    tmpResourceAmount++;
                    resourceAmount_WithLock = tmpResourceAmount;
                }
            }
        }

        private static void DeadLockExample()
        {
            object lock1 = new object();
            object lock2 = new object();
            Thread thread1 = new Thread(() =>
            {
                lock (lock1)
                {
                    Console.WriteLine("Thread 1 acquired lock1");
                    Thread.Sleep(100); // Simulate some work
                    lock (lock2)
                    {
                        Console.WriteLine("Thread 1 acquired lock2");
                    }
                }
            });
            Thread thread2 = new Thread(() =>
            {
                lock (lock2)
                {
                    Console.WriteLine("Thread 2 acquired lock2");
                    Thread.Sleep(100); // Simulate some work
                    lock (lock1)
                    {
                        Console.WriteLine("Thread 2 acquired lock1");
                    }
                }
            });
            thread1.Start();
            thread2.Start();
            thread1.Join();
            thread2.Join();
        }

        public static void DoWork(object obj)
        {
            Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} is started working with: {obj}");
            Thread.Sleep(500); // Simulate work
            Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} finished work with: {obj}");
        }
    }
}
