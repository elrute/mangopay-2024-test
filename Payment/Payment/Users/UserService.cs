using Payment.Core.Contract.Model;
using Payment.Core.Contract.Service;
using System;
using System.Collections.Generic;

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
            throw new NotImplementedException();
        }
    }
}