using Payment.Core.Contract.Model;
using System.Collections.Generic;
using System.Linq;

namespace Payment.Users
{
    public class UserMemoryRepository
    {
        private static Dictionary<string, User> _users = new Dictionary<string, User>();        

        public static User FindUser(string id)
        {
            return _users.ContainsKey(id) ? _users[id] : null;
        }

        public static void Save(User user)
        {
            _users.Add(user.Id, user);
        }

        public static void Delete(string id)
        {
            var toDelete = FindUser(id);

            //remove it from all friends' lists
            foreach (var user in _users.Values)
            {
                if (user.Friends.Contains(toDelete))
                {
                    user.Friends.Remove(toDelete);
                }
            }                

            _users.Remove(id);                            
        }

        public static void AddFriend(string id, IUser friendUser)
        {
            var user = FindUser(id);
            if (user != null && !user.Friends.Contains(friendUser))
            {
                user.Friends.Add(friendUser);
            }            
        }

        public static IReadOnlyList<IUser> GetCommonFriends(string idUser1, string idUser2)
        {
            var user1Friends = FindUser(idUser1).Friends;
            var user2Friends = FindUser(idUser2).Friends;

            return user1Friends.Intersect(user2Friends).ToList();
        }
    }
}