using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Canteen_PosIventory_system.Models;

namespace Canteen_PosIventory_system.Data
{
    public class UserRepository : IUserRepository
    {
        private const string SelectUsers =
            "SELECT u.UserId, u.Username, u.FullName, u.PasswordHash, u.IsActive, r.RoleName " +
            "FROM Users u INNER JOIN Roles r ON r.RoleId = u.RoleId ";

        public User GetByUsername(string username)
        {
            using (MySqlConnection connection = Database.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(
                SelectUsers + "WHERE u.Username = @username", connection))
            {
                command.Parameters.AddWithValue("@username", username);
                connection.Open();

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return Map(reader);
                }
            }
        }

        public List<User> GetAll()
        {
            List<User> users = new List<User>();

            using (MySqlConnection connection = Database.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(
                SelectUsers + "ORDER BY u.FullName", connection))
            {
                connection.Open();

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(Map(reader));
                    }
                }
            }

            return users;
        }

        public void Add(User user, string roleName)
        {
            using (MySqlConnection connection = Database.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(
                "INSERT INTO Users (Username, FullName, PasswordHash, RoleId) " +
                "VALUES (@username, @fullName, @passwordHash, " +
                "(SELECT RoleId FROM Roles WHERE RoleName = @roleName))", connection))
            {
                command.Parameters.AddWithValue("@username", user.Username);
                command.Parameters.AddWithValue("@fullName", user.FullName);
                command.Parameters.AddWithValue("@passwordHash", user.PasswordHash);
                command.Parameters.AddWithValue("@roleName", roleName);

                connection.Open();

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (MySqlException ex) when (ex.Number == 1062)
                {
                    // 1062 = duplicate entry (Username is UNIQUE)
                    throw new InvalidOperationException("That username is already taken.");
                }
            }
        }

        public void SetActive(int userId, bool isActive)
        {
            using (MySqlConnection connection = Database.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(
                "UPDATE Users SET IsActive = @isActive WHERE UserId = @userId", connection))
            {
                command.Parameters.AddWithValue("@isActive", isActive ? 1 : 0);
                command.Parameters.AddWithValue("@userId", userId);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private static User Map(MySqlDataReader reader)
        {
            // RoleAccess builds the right subclass (Admin / Cashier) from the role name.
            User user = RoleAccess.Create(Convert.ToString(reader["RoleName"]));

            user.UserId = Convert.ToInt32(reader["UserId"]);
            user.Username = Convert.ToString(reader["Username"]);
            user.FullName = Convert.ToString(reader["FullName"]);
            user.PasswordHash = Convert.ToString(reader["PasswordHash"]);
            user.IsActive = Convert.ToInt32(reader["IsActive"]) != 0;

            return user;
        }
    }
}