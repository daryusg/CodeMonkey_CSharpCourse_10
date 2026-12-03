using System.Diagnostics;

namespace Asserts__Unit_Testing
{
    //Asserts, Unit Testing

    internal class Program
    {
        static void Main(string[] args)
        {
            Player player;
            try
            {
                //player = new Player("test");
                player = new Player(null);
                //Test passed
                var length = player.GetPlayerNameLength();
                Console.WriteLine($"Name: {player.GetPlayerName()}, Name length: {length}");
            }
            catch (Exception ex)
            {
                //Test failed
                Console.WriteLine("Test failed.");
            }
        }

        public class Player
        {
            private string playerName;

            public Player(string playerName)
            {
                if(playerName == null)
                {
                    //throw new ArgumentNullException(nameof(playerName), "Player name cannot be null."); //throws back to calling try...catch.
                    playerName = "Default Player"; //if playerName is null, assign a default value instead of throwing an exception.
                }
                //Note: the Debug class only runs in Debug mode/configuration ie if i run the program in Release mode, the assert will not be executed.
                //it's used to check for conditions that should never happen in the code
                Debug.Assert(playerName != null, "Player name cannot be null."); //acts like a breakpoint, if the condition is false, it will throw an exception and stop the execution of the program
                Trace.Assert(playerName != null, "Player name cannot be null."); //similar to Debug.Assert but it runs in all configurations, including Release mode.
                this.playerName = playerName;
            }

            public int GetPlayerNameLength()
            {
                return playerName.Length;
            }

            public string GetPlayerName()
            {
                return playerName;
            }
        }
    }
}
