using Payment.Core.Contract.Model;
using System.Collections.Generic;
using System.Linq;

namespace Payment.Users
{
    public class UserMemoryRepository
    {
        private static Dictionary<string, User> _users = new Dictionary<string, User>();
        private static Dictionary<string, List<User>> _usersFriends = new Dictionary<string, List<User>>();

        public static User FindUser(string id)
        {
            return _users[id];
        }

        public static void Save(User user)
        {
            _users.Add(user.Id, user);
        }

        public static void Delete(string id)
        {
            _users.Remove(id);
        }

        public static void AddFriend(string id, IUser friendUser)
        {
            if (_usersFriends.ContainsKey(id))
            {
                _usersFriends[id].Add(friendUser as User);
            }
            else
            {
                _usersFriends[id] = new List<User> { friendUser as User };
            }
        }

        public static IReadOnlyList<IUser> GetCommonFriends(string idUser1, string idUser2)
        {
            var user1Friends = _usersFriends[idUser1];
            var user2Friends = FindUser(idUser2).Friends;

            return user1Friends.Intersect(user2Friends).ToList();
        }
    }
}