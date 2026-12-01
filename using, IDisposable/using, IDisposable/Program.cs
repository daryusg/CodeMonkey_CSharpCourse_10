namespace using__IDisposable
{
    //using, IDisposable

    internal class Program
    {
        static void Main(string[] args)
        {
            //FileStream fileStream=File.Open("test.txt", FileMode.Open);
            //fileStream.Read(new Span<byte>());
            //fileStream.Dispose();
            //or
            using(FileStream fileStream = File.Open("test.txt", FileMode.OpenOrCreate))
            {
                fileStream.Read(new Span<byte>());
            }

            using (SaveSystem saveSystem = new()) //prior to inheritance from IDisposable: CS1674 'Program.SaveSystem': type used in a using statement must implement 'System.IDisposable'.
            {
                saveSystem.SavePlayerData();
                saveSystem.SaveObjectData();
            }
        }

        internal class  SaveSystem : IDisposable
        {
            private FileStream fileStream;
            private string msg1, msg2;


            public SaveSystem()
            {
                fileStream = File.Open("test.txt", FileMode.OpenOrCreate);
            }

            public void SavePlayerData()
            {
                // Save player data to fileStream
                using (StreamWriter writer = new StreamWriter(fileStream, leaveOpen: true))
                {
                    try
                    {
                        msg1 = $"{DateTime.UtcNow}: Writing player data to file";
                        Console.WriteLine(msg1);
                        writer.WriteLine(msg1);
                        msg2 = $"{DateTime.UtcNow}: Player data written to file";
                        Console.WriteLine(msg2);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error occurred while writing player data: {ex.Message}");
                    }
                }
            }

            public void SaveObjectData()
            {
                // Save object data to fileStream
                using (StreamWriter writer = new StreamWriter(fileStream, leaveOpen: true))
                {
                    try
                    {
                        msg1 = $"{DateTime.UtcNow}: Writing object data to file";
                        Console.WriteLine(msg1);
                        writer.WriteLine(msg1);
                        msg2 = $"{DateTime.UtcNow}: Object data written to file";
                        Console.WriteLine(msg2);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error occurred while writing object data: {ex.Message}");
                    }
                }
            }

            public void Dispose()
            {
                // Cleanup code here
                fileStream.Dispose();
            }

            ~SaveSystem()
            {
                Dispose();
            }
        }
    }
}
