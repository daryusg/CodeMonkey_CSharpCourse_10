namespace async_await_Task
{
    //async await Task

    internal class Program
    {
        private static bool ContactWebServer1_finished = false; //my workaround for infinite loop after ContactWebServer1 call
        private static string serverReturnData;
        private static readonly int shortDelay = 1000, longDelay = 3000;

        //static void Main(string[] args)
        //static async void Main(string[] args) //CS5001 Program does not contain a static 'Main' method suitable for an entry point
        static async Task Main(string[] args)
        {
            bool doContactWebServerStuff = true;
            if (doContactWebServerStuff)
            {
                ContactWebServer1(1);
                while (!ContactWebServer1_finished)
                {
                    Console.WriteLine("Doing other work in Main()!");
                    Thread.Sleep(shortDelay);
                }

                Task task = ContactWebServer2(2);
                while (true)
                {
                    task.Wait(); //would blocks the main thread until the task is completed
                    if (task.IsCompleted)
                    {
                        Console.WriteLine("Got data from server: {0}", serverReturnData);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Doing other work in Main()!");
                        Thread.Sleep(shortDelay);
                    }
                }

                await ContactWebServer2(3);

                string data = await ContactWebServer3(4);
                Console.WriteLine($"Got data from server: {data}");

                Console.WriteLine($"Got data from server: {await ContactWebServer3(5)}");
            }
            //-------------------------------------------------------------------------------
            bool doSynchronousStuff = false;
            if (doSynchronousStuff)
            {
                //synchronous execution of async methods
                await CookEggs();
                await CookBacon();
                await MakeToast();
                Console.WriteLine("Breakfast is ready!");
            }

            bool doAsynchronousStuff = true;
            if (doAsynchronousStuff)
            {
                //asynchronous execution of async methods in parallel
                Task eggsTask = CookEggs();
                Task baconTask = CookBacon();
                Task toastTask = MakeToast();
                // Wait for all tasks to complete
                await Task.WhenAll(eggsTask, baconTask, toastTask);
                Console.WriteLine("Breakfast is ready!");
            }
        }

        //-------------------------------------------------------------------------------

        public static async Task CookEggs()
        {
            Console.WriteLine("Cooking eggs...");
            await Task.Delay((longDelay * 15) / 10); //1.5 times longDelay (workaround for Task.Delay() not accepting double values)
            Console.WriteLine("Eggs are ready!");
        }

        public static async Task CookBacon()
        {
            Console.WriteLine("Cooking bacon...");
            await Task.Delay(longDelay * 2);
            Console.WriteLine("Bacon is ready!");
        }

        public static async Task MakeToast()
        {
            Console.WriteLine("Making toast...");
            await Task.Delay(longDelay);
            Console.WriteLine("Toast is ready!");
        }

        //-------------------------------------------------------------------------------

        public static async void ContactWebServer1(int i)
        {
            Console.WriteLine($"Contacting web server ({i})...");
            //Task.Delay(3000); ////simulate a 3 second delay. no delay will be seen because this is not awaited
            await Task.Delay(longDelay); //simulate a 3 second delay
            Console.WriteLine("Got response!");
            ContactWebServer1_finished = true;
        }

        public static async Task ContactWebServer2(int i)
        {
            Console.WriteLine($"Contacting web server ({i})...");
            await Task.Delay(longDelay);
            serverReturnData = "Data from server";
            Console.WriteLine("Got response!");
        }

        public static async Task<string> ContactWebServer3(int i)
        {
            await ContactWebServer2(i);
            return serverReturnData;
        }
    }
}
