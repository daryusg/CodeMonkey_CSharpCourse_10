using System.Xml.Linq;

namespace LINQ
{
    //LINQ

    internal class Program
    {
        public enum Team
        {
            Red,
            Blue
        }

        static void Main(string[] args)
        {
            List<Player> players = new List<Player>
            {
                new Player { Name = "Code Monkey", Team = Team.Red },
                new Player { Name = "Iron Man", Team = Team.Blue },
                new Player { Name = "Black Widow", Team = Team.Red },
                new Player { Name = "Captain America", Team = Team.Blue }
            };

            //players. //at bottom of ctrl+space: "<Show all>", "Show only Properties"", "Show only Methods", "Show only Extension methods", "Show only Snippets"

            //-------------------------------------------------------------------------------
            //Linq method syntax (note: ToList or [..] forces immediate execution)
            //-------------------------------------------------------------------------------
            List<Player> redTeamPlayers1 = players.Where(p => p.Team == Team.Red).ToList();
            List<Player> blueTeamPlayers1 = [..players.Where(p => p.Team == Team.Blue)];

            Console.WriteLine($"(method syntax) {Team.Red} Team Players:");
            foreach (Player player in redTeamPlayers1)
            {
                Console.WriteLine(player);
            }

            Console.WriteLine();

            Console.WriteLine($"(method syntax) {Team.Blue} Team Players:");
            foreach(Player player in blueTeamPlayers1)
            {
                Console.WriteLine(player);
            }

            Console.WriteLine();
            //-------------------------------------------------------------------------------
            //Linq query syntax, deferred execution
            //-------------------------------------------------------------------------------
            IEnumerable<Player> blueTeamPlayers2 = from player in players
                                                   where player.Team == Team.Blue
                                                   select player;
            //SELECT * FROM PLAYERS WHERE Team = 'Blue'
            Console.WriteLine($"(query syntax) {Team.Blue} Team Players:");
            foreach (Player player in blueTeamPlayers2) //<---forces immediate execution
            {
                Console.WriteLine(player);
            }

            Console.WriteLine();
            //-------------------------------------------------------------------------------
            //XML file (*query syntax, deferred execution)
            //-------------------------------------------------------------------------------
            WriteTestData();

            XElement contacts = XElement.Load("Contacts.xml");
            var data =
                from contact in contacts.Elements("Record")
                //where (string)contact.Element("FirstName") == "Code2"
                where (string)contact.Element("LastName") == "Monkey"
                select contact;

            foreach (var record in data)
            {
                Console.WriteLine(record);
            }
        }

        public class Player
        {
            public string Name { get; set; }
            public Team Team { get; set; }

            public override string ToString()
            {
                return $"{Name}, {Team}";
            }
        }



        private static void WriteTestData()
        {
            XElement contacts = new XElement("Contacts",

                new XElement("Record",
                    new XElement("FirstName", "John"),
                    new XElement("LastName", "Smith"),
                    new XElement("Email", "john.smith@email.com")
                ),

                new XElement("Record",
                    new XElement("FirstName", "Code1"),
                    new XElement("LastName", "Monkey"),
                    new XElement("Email", "code1.monkey@email.com")
                ),

                new XElement("Record",
                    new XElement("FirstName", "Code2"),
                    new XElement("LastName", "Monkey"),
                    new XElement("Email", "code2.monkey@email.com")
                ),

                new XElement("Record",
                    new XElement("FirstName", "Code3"),
                    new XElement("LastName", "Monkey"),
                    new XElement("Email", "code3.monkey@email.com")
                ),

                new XElement("Record",
                    new XElement("FirstName", "David"),
                    new XElement("LastName", "Brown"),
                    new XElement("Email", "david.brown@email.com")
                ),

                new XElement("Record",
                    new XElement("FirstName", "Emma"),
                    new XElement("LastName", "Wilson"),
                    new XElement("Email", "emma.wilson@email.com")
                ),

                new XElement("Record",
                    new XElement("FirstName", "James"),
                    new XElement("LastName", "Thomas"),
                    new XElement("Email", "james.thomas@email.com")
                ),

                new XElement("Record",
                    new XElement("FirstName", "Olivia"),
                    new XElement("LastName", "Davies"),
                    new XElement("Email", "olivia.davies@email.com")
                ),

                new XElement("Record",
                    new XElement("FirstName", "William"),
                    new XElement("LastName", "Evans"),
                    new XElement("Email", "william.evans@email.com")
                ),

                new XElement("Record",
                    new XElement("FirstName", "Charlotte"),
                    new XElement("LastName", "Thomas"),
                    new XElement("Email", "charlotte.thomas@email.com")
                ),

                new XElement("Record",
                    new XElement("FirstName", "George"),
                    new XElement("LastName", "Roberts"),
                    new XElement("Email", "george.roberts@email.com")
                ),

                new XElement("Record",
                    new XElement("FirstName", "Amelia"),
                    new XElement("LastName", "Walker"),
                    new XElement("Email", "amelia.walker@email.com")
                )
            );

            contacts.Save("Contacts.xml");

            Console.WriteLine("Contacts.xml successfully created.");
        }
    }
}
