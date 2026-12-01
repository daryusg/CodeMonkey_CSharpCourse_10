using System;
using System.Runtime.CompilerServices;

namespace Tuples
{
    //Tuples
    //similar to anonymous types, allows creation of nameless types.
    //https://learn.microsoft.com/en-us/dotnet/standard/base-types/choosing-between-anonymous-and-tuple

    internal class Program
    {
        static void Main(string[] args)
        {
            //tuples consist of 2+ fields
            //as opposed to anonymous types, tuples are read/write 

            var myTuple1 = ("Code Monkey 1", 99);
            Console.WriteLine($"{nameof(myTuple1)}: {myTuple1}");

            Console.WriteLine();
            
            string playerName = "Code Monkey 2";
            int power = 36;
            var myTuple2 = (name: playerName, value: power);
            Console.WriteLine($"{nameof(myTuple2)}: {myTuple2}");
            Console.WriteLine($"{nameof(myTuple2)}: {nameof(myTuple2.Item1)}:{myTuple2.Item1}, {nameof(myTuple2.Item2)}:{myTuple2.Item2}");
            Console.WriteLine($"{nameof(myTuple2)}: {nameof(myTuple2.name)}:{myTuple2.name}, {nameof(myTuple2.value)}:{myTuple2.value}");
            myTuple2.name = "Iron Man 1";
            Console.WriteLine($"{nameof(myTuple2)}: {nameof(myTuple2.name)}:{myTuple2.name}, {nameof(myTuple2.value)}:{myTuple2.value}");

            Console.WriteLine();

            playerName = "Code Monkey 3";
            power = 81;
            var myTuple3 = (playerName, power);
            Console.WriteLine($"{nameof(myTuple3)}: {nameof(myTuple3.Item1)}:{myTuple3.Item1}, {nameof(myTuple3.Item2)}:{myTuple3.Item2}");
            Console.WriteLine($"{nameof(myTuple3)}: {nameof(myTuple3.playerName)}:{myTuple3.playerName}, {nameof(myTuple3.power)}:{myTuple3.power}");

            Console.WriteLine();

            (string, int) myTuple4 = ("Code Monkey 4", 72);
            myTuple4.Item1 = "Iron Man 4";
            Console.WriteLine($"{nameof(myTuple4)}: {myTuple4}");

            Console.WriteLine();

            (string playerName, int power) myTuple5 = ("Iron Man 5", 90);
            myTuple5.Item1 = "Code Monkey 5a";
            myTuple5.playerName = "Code Monkey 5b";
            Console.WriteLine($"{nameof(myTuple5)}: {myTuple5}");
            Console.WriteLine($"{nameof(myTuple5)}: {nameof(myTuple5.Item1)}:{myTuple5.Item1}, {nameof(myTuple5.power)}:{myTuple5.power}");

            Console.WriteLine();

            var bigTuple = (1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20);
            var smallTuple = (1, 2, 3, 4, 5, 6, 7);
            bigTuple.Item10 = 15;
            Console.WriteLine($"{nameof(bigTuple)}: {bigTuple}");
            Console.WriteLine($"{nameof(smallTuple)}: {smallTuple}");

            Console.WriteLine();

            var tuple1 = GetTuple1();
            Console.WriteLine($"{nameof(tuple1)}: {tuple1}");
            Console.WriteLine($"{nameof(tuple1)}: {nameof(tuple1.Item1)}:{tuple1.Item1}, {nameof(tuple1.Item2)}:{tuple1.Item2}");

            Console.WriteLine();

            var tuple2 = GetTuple2();
            Console.WriteLine($"{nameof(tuple2)}: {tuple2}");
            Console.WriteLine($"{nameof(tuple2)}: {nameof(tuple2.Item1)}:{tuple2.Item1}, {nameof(tuple2.Item2)}:{tuple2.Item2}");
            Console.WriteLine($"{nameof(tuple2)}: {nameof(tuple2.playerName)}:{tuple2.playerName}, {nameof(tuple2.power)}:{tuple2.power}");

            Console.WriteLine();

            //(string playerName2, int power2) = tuple2;
            //or
            var (playerName2, power2) = tuple2;
            Console.WriteLine($"{nameof(playerName2)}: {playerName2}, {nameof(power2)}: {power2}");

            Console.WriteLine();

            var tuple3a = (false, 5.2341f);
            var tuple3 = GetTuple3(tuple3a);
            Console.WriteLine($"{nameof(tuple3)}: {tuple3}");

            Console.WriteLine();

            //(string playerName, int power) tuple4 = ("Iron Man 4", 36);
            //or
            System.ValueTuple<string, int> tuple4 = ("Iron Man 4", 36); //value type, mutable
            Console.WriteLine($"{nameof(tuple4)}: {tuple4}");
            Console.WriteLine($"{nameof(tuple4)}.GetType(): {tuple4.GetType()}"); //tuple4.GetType(): System.ValueTuple`2[System.String,System.Int32]

            Console.WriteLine();

            //System.ValueTuple - stored in fields, mutable, value type
            //System.Tuple - stored in properties, immutable, reference type (similar to anonymous types)

            //System.Tuple<string, int> tuple5 = new System.Tuple<string, int>("Iron Man 5", 63); //reference type, immutable
            //or
            //System.Tuple<string, int> tuple5 = new("Iron Man 5", 63); //reference type, immutable
            //or
            //(string, int) tuple5 = new("Iron Man 5", 63); //reference type, immutable
            //or
            //var (playerName5, power5) = ("Iron Man 5", 63); //value type, mutable
            //or (not)
            //var (playerName5, power5) tuple5 = ("Iron Man 5", 63); //Note: cannot combine var with an explicitly named variable(tuple5) in this way
            //var (playerName5, power5) = ("Iron Man 5", 63); //Note: Use var with tuple deconstruction.
            //or
            (string playerName5, int power5) tuple5 = new("Iron Man 5", 63); //reference type, immutable
            Console.WriteLine($"{nameof(tuple5)}: {tuple5}. {nameof(tuple5.playerName5)}: {tuple5.playerName5}, {nameof(tuple5.power5)}: {tuple5.power5}");
            Console.WriteLine($"{nameof(tuple5)}: {tuple5}. {nameof(tuple5.Item1)}: {tuple5.Item1}, {nameof(tuple5.Item2)}: {tuple5.Item2}");

            //https://learn.microsoft.com/en-us/dotnet/standard/base-types/choosing-between-anonymous-and-tuple
        }

        public static (string, int) GetTuple1()
        {
            return ("test1", 1);
        }

        public static (string playerName, int power) GetTuple2()
        {
            return ("test2", 63);
        }

        public static (string playerName, int power, bool b, float f) GetTuple3((bool b, float f) tuple)
        {
            return ("test3", 63, !tuple.b, tuple.f*2);
        }
    }
}
