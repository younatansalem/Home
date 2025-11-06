using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Home
{
    public class User
    {
        public string Username { get; set; }
        public List<string> Friends { get; private set; }

        public User(string username)
        {
            Username = username;
            Friends = new List<string>();
        }
        public bool AddFriend(string friendName)
        {
            if (Friends.Contains(friendName)==false&&friendName!="")
            {
                Friends.Add(friendName);
                Console.WriteLine($"successfully Added {Username}  {friendName}");
                return true;
            }
            return false;
        }

        public bool RemoveFriend(string friendName)
        {
                        if (Friends.Contains(friendName))
            {
                Friends.Remove(friendName);
                return true;
            }
            return false;
        }

        public void PrintFriends()
        {
                        Console.WriteLine("Friends of " + Username + ":");
            foreach (var friend in Friends)
            {
                Console.WriteLine( friend);
            }
        }

        public Dictionary<string, List<string> > GetFriendsOfFriends(Dictionary<string, User> network)
        {
            Dictionary<string, List<string>> getNew = new Dictionary <string,List<string>>();
            foreach (var friend in Friends)
            {
                if (network.TryGetValue(friend, out User user))
                {
                    getNew.Add(user.Username, user.Friends);
                }
            }
            return getNew;

        }



    }

}
