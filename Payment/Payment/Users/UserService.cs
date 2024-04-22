using Payment.Core.Contract.Model;
using Payment.Core.Contract.Service;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Payment.Users
{
    public class UserService : IUserService
    {
        public IUser GetUser(string id)
        {
            return UserMemoryRepository.FindUser(id);
        }

        public IUser CreateUser(string name)
        {
            var user = new User(name);
            UserMemoryRepository.Save(user);
            return user;
        }

        public void DeleteUser(IUser user)
        {
            UserMemoryRepository.Delete(user.Id);
        }

        public void AddFriendship(IUser user1, IUser user2)
        {
            UserMemoryRepository.AddFriend(user1.Id, user2);
            UserMemoryRepository.AddFriend(user2.Id, user1);
        }
        public IReadOnlyList<IUser> GetCommonFriends(IUser user1, IUser user2)
        {
            return UserMemoryRepository.GetCommonFriends(user1.Id, user2.Id);
        }
        
        public IReadOnlyList<IUser> GetConnectionList(IUser user1, IUser user2, uint maxLevel)
        {
            if (user1.Friends.Contains(user2))
            {
                return new[] { user1, user2 };
            }
            else
            {
                return GetConnectionList(new[] { user1 }, user2, maxLevel);
            }

        }

        private IReadOnlyList<IUser> GetConnectionList(IList<IUser> breadCrumb, IUser user2, uint maxLevel)
        {
            if (maxLevel > 0)
            {

                var commonFriends = GetCommonFriends(breadCrumb.Last(), user2);

                if (commonFriends.Any())
                {
                    breadCrumb.Add(commonFriends.First());
                    breadCrumb.Add(user2);
                    return breadCrumb.ToList().AsReadOnly();
                }
                else if (breadCrumb.Last().Friends.Any())
                {
                    return breadCrumb.Last().Friends
                        .Where(f => !breadCrumb.Contains(f))
                        .Select(x => GetConnectionList(breadCrumb.Concat(new[] { x }).ToList(), user2, --maxLevel))
                        .Where(list => list.Count > 0)
                        .OrderBy(list => list.Count)
                        .FirstOrDefault(new List<IUser>().AsReadOnly());
                }

            }


            return new List<IUser>().AsReadOnly();
        }
    }
}