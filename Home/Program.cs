namespace Home
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Mission 1: SocialApp (User Class Test) ---");
            RunMission1();

            Console.WriteLine("\n--- Mission 2: High Scores ---");
            RunMission2();

            Console.WriteLine("\n--- Mission 3: Console Piano ---");
         //   RunMission3();

            Console.WriteLine("\n--- Challenge Mission: Spam Filter ---");
           // RunChallengeMission();
        }
        public static void RunMission1()
        {
            var allUsers = new Dictionary<string, User>();

            User alice = new User("Alice");
            User bob = new User("Bob");
            User charlie = new User("Charlie");

            allUsers.Add(alice.Username, alice);
            allUsers.Add(bob.Username, bob);
            allUsers.Add(charlie.Username, charlie);

            // 2. בדיקת הוספה
            Console.WriteLine("Testing AddFriend:");
            alice.AddFriend("Bob");
            alice.AddFriend("Charlie");
            bob.AddFriend("Alice");

            // 3. בדיקת כפילות
            Console.WriteLine("\nTesting duplicate AddFriend (should fail silently or return false):");
            bool result = alice.AddFriend("Bob");
            Console.WriteLine($"Adding Bob again returned: {result}");

            // 4. בדיקת הדפסה
            Console.WriteLine("\nTesting PrintFriends:");
            alice.PrintFriends();
            bob.PrintFriends();

            // 5. בדיקת מחיקה
            Console.WriteLine("\nTesting RemoveFriend:");
            alice.RemoveFriend("Charlie");
            alice.PrintFriends();
        }
             // =============================================
             // ========== משימה 2 - מקום למילוי ==========
             // =============================================
    public static void RunMission2()
        {
            // TODO: כתבו כאן את הקוד שלכם למשימה 2
            // צרו מילון, הוסיפו ערכים, עדכנו, בדקו בבטחה, סרקו והדפיסו

            Console.WriteLine("RunMission2() is not implemented yet.");
            Dictionary<string, int> highScores = new Dictionary<string, int>();

            highScores.Add("NinjaMan", 9500);
            highScores.Add("CodeQueen", 12000);
            highScores.Add("PixelPal", 7200);
            highScores["NinjaMan"] = 9900;

            if(highScores.TryGetValue("shadow", out int score))
            {
                Console.WriteLine($"shadow's high score: {score}");
            }
            else
            {
                Console.WriteLine("shadow not found in high scores.");
            }
            int highestScore = highScores["NinjaMan"];
            foreach(KeyValuePair<string,int> pair in highScores)
            {
                                Console.WriteLine($"{pair.Key}: {pair.Value}");
            }
            highScores.Remove("PixelPal");

        }







    }

}

