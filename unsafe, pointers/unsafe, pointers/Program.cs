using System.Reflection;

namespace unsafe__pointers
{
    //unsafe, pointers

    //ill advised
    //use unsafe code only when necessary, as it can lead to security vulnerabilities and memory corruption if not handled properly.


    //IMPORTANT: CS0227 Unsafe code may only appear if compiling with /unsafe
    //FIX: In Visual Studio, right-click on the project in Solution Explorer, select "Properties", go to the "Build" tab, and check the "Allow unsafe code" option.
    //     Alternatively, you can edit the .csproj file and add <AllowUnsafeBlocks>True</AllowUnsafeBlocks> within a <PropertyGroup>.


    //internal unsafe class Program //class can be marked as unsafe
    internal class Program
    {
        //unsafe static void Main(string[] args) //method can be marked as unsafe
        static void Main(string[] args)
        {

            unsafe //code block can be marked as unsafe
            {
                int number = 42;
                int* pointer = &number;
                Console.WriteLine("Value of number: " + number);
                Console.WriteLine("Address of number: " + (long)pointer);
                Console.WriteLine("Value at pointer: " + *pointer);
                // Modifying the value through the pointer
                *pointer = 100;
                Console.WriteLine("New value of number: " + number);
            }

            Console.WriteLine();

            unsafe
            {
                int* intArrayPtr = stackalloc int[10]; // Allocate an array of 10 integers on the stack
                intArrayPtr += 5; // Move the pointer to the 6th element of the array
                for (int i = 0; i < 20; i++) //Note: this also works even though the array is only 10 elements long. now, it will read beyond the allocated memory.
                    //normally, this produces an out of range exception.
                //for(int i = 0; i < 10; i++)
                {
                    Console.WriteLine(intArrayPtr[i]);
                    //intArrayPtr[i] = i * 10; // Assign values to the array
                }
                Console.WriteLine(((IntPtr)intArrayPtr).ToString("x"));

                Console.WriteLine();

                GameData gameData = new() { coins = 100, isGameOver = false };
                GameData* gameDataPtr = &gameData;
                gameDataPtr->coins += 50; // Modify the coins field through the pointer
                gameDataPtr->isGameOver = false; // Modify the isGameOver field through the pointer
                Console.WriteLine($"Coins: {gameDataPtr->coins}, Is Game Over: {gameDataPtr->isGameOver}");

                Console.WriteLine();

                int a = 5;
                //PowerTwo(a); //CS1503 Argument 1: cannot convert from 'int' to 'int*'
                PowerTwo(&a); //Note: a is amended from inside PowerTwo as it is passed by reference using a pointer.
                Console.WriteLine($"Squared value: {a}");

                Console.WriteLine();

                //byte[] bytes = new byte[] { 1, 2, 3, 4, 5 };
                byte[] bytes = [1, 2, 3, 4, 5]; 
                fixed(byte* bytesPtr = bytes) //bytes is accessed safely in the block (and the pointer is fixed to the memory location of the byte array for the duration of the block).
                {
                    // Use bytesPtr to access the fixed memory location of the byte array
                }
            }
        }

        public struct GameData
        {
            public int coins;
            public bool isGameOver;
        }

        //public static void PowerTwo(int* numberPtr) //CS0214 Pointers and fixed size buffers may only be used in an unsafe context
        public static unsafe void PowerTwo(int* numberPtr)
        {
            *numberPtr *= *numberPtr; // Square the value pointed to by numberPtr
        }
    }
}
