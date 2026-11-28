using System;
using System.Collections.Generic;
using Canteen_PosIventory_system.Data;
using Canteen_PosIventory_system.Models;
using Canteen_PosIventory_system.Security;

namespace Canteen_PosIventory_system.Managers
{
    public class UserManager
    {
        private readonly IUserRepository _users;

        public UserManager(IUserRepository users)
        {
            _users = users;
        }

        public User Login(string username, string password)
        {
            User user = _users.GetByUsername(username);

            if (user == null || !user.IsActive)
            {
                return null;
            }

            if (!PasswordHasher.Verify(password, user.PasswordHash))
            {
                return null;
            }

            return user;
        }

        public void CreateUser(string username, string fullName, string password, string roleName, User createdBy)
        {
            if (!createdBy.CanManageUsers)
            {
                throw new UnauthorizedAccessException("Only an admin can add employees.");
            }

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(fullName))
            {
                throw new ArgumentException("Username and full name are required.");
            }

            if (password == null || password.Length < 6)
            {
                throw new ArgumentException("Password must be at least 6 characters.");
            }

            User user = RoleAccess.Create(roleName);
            user.Username = username.Trim();
            user.FullName = fullName.Trim();
            user.PasswordHash = PasswordHasher.Hash(password);

            _users.Add(user, roleName);
        }

        public List<User> GetAll()
        {
            return _users.GetAll();
        }

        public void Deactivate(int userId, User requestedBy)
        {
            if (!requestedBy.CanManageUsers)
            {
                throw new UnauthorizedAccessException("Only an admin can deactivate employees.");
            }

            if (userId == requestedBy.UserId)
            {
                throw new InvalidOperationException("You cannot deactivate your own account.");
            }

            _users.SetActive(userId, false);
        }
    }
}