using Payment.Core.Contract.Model;
using System.Collections.Generic;
using System.Linq;

namespace Payment.Users
{
    public class UserMemoryRepository
    {
        private static Dictionary<string, User> _users = new Dictionary<string, User>();
        private static Dictionary<string, List<User>> _reverseIndex = new Dictionary<string, List<User>>();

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

            if (_reverseIndex.ContainsKey(id))
            {
                foreach (var user in _reverseIndex[id])
                {
                    user.Friends.Remove(toDelete);
                }

                _reverseIndex.Remove(id);
            }            
            
            _users.Remove(id);                            
        }

        public static void AddFriend(string id, IUser friendUser)
        {
            var user = FindUser(id);
            if (user != null && !user.Friends.Contains(friendUser))
            {
                user.Friends.Add(friendUser);

                if (_reverseIndex.ContainsKey(friendUser.Id))
                {
                    _reverseIndex[friendUser.Id].Add(user);
                }
                else
                {
                    _reverseIndex.Add(friendUser.Id, new[] { user }.ToList());
                }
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