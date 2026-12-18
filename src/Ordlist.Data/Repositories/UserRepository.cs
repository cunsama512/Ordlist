using System;
using System.Collections.Generic;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;

namespace Ordlist.Data.Repositories
{
    public class UserRepository
    {
        private readonly DbHelper _db;

        public UserRepository(DbHelper db)
        {
            _db = db;
        }

        public User? Authenticate(string username, string password)
        {
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT UserId, Username, PasswordHash, FullName, Role, IsActive, CreatedAt
                FROM Users
                WHERE Username = @u AND PasswordHash = @p AND IsActive = 1
                LIMIT 1;";
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return MapUser(reader);
        }

        public List<User> GetAllUsers(bool includeInactive = false)
        {
            var list = new List<User>();
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = includeInactive
                ? "SELECT UserId, Username, PasswordHash, FullName, Role, IsActive, CreatedAt FROM Users ORDER BY Role, FullName;"
                : "SELECT UserId, Username, PasswordHash, FullName, Role, IsActive, CreatedAt FROM Users WHERE IsActive = 1 ORDER BY Role, FullName;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var u = MapUser(reader);
                u.PasswordHash = string.Empty; // Không lộ mật khẩu ra UI
                list.Add(u);
            }
            return list;
        }

        public int AddUser(string username, string password, string fullName, UserRole role)
        {
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Users (Username, PasswordHash, FullName, Role, IsActive)
                VALUES (@u, @p, @fn, @r, 1);
                SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("@u", username.Trim());
            cmd.Parameters.AddWithValue("@p", password);
            cmd.Parameters.AddWithValue("@fn", fullName.Trim());
            cmd.Parameters.AddWithValue("@r", role.ToString());
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void UpdateUser(int userId, string fullName, UserRole role, bool isActive)
        {
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE Users
                SET FullName = @fn, Role = @r, IsActive = @act
                WHERE UserId = @id;";
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.Parameters.AddWithValue("@fn", fullName.Trim());
            cmd.Parameters.AddWithValue("@r", role.ToString());
            cmd.Parameters.AddWithValue("@act", isActive ? 1 : 0);
            cmd.ExecuteNonQuery();
        }

        public void UpdatePassword(int userId, string newPassword)
        {
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Users SET PasswordHash = @p WHERE UserId = @id;";
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.Parameters.AddWithValue("@p", newPassword);
            cmd.ExecuteNonQuery();
        }

        public bool VerifyCurrentPassword(int userId, string currentPassword)
        {
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Users WHERE UserId = @id AND PasswordHash = @p AND IsActive = 1;";
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.Parameters.AddWithValue("@p", currentPassword);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public void DeactivateUser(int userId)
        {
            using var conn = _db.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Users SET IsActive = 0 WHERE UserId = @id;";
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }

        private static User MapUser(Microsoft.Data.Sqlite.SqliteDataReader reader)
        {
            return new User
            {
                UserId = reader.GetInt32(0),
                Username = reader.GetString(1),
                PasswordHash = reader.GetString(2),
                FullName = reader.GetString(3),
                Role = Enum.TryParse<UserRole>(reader.GetString(4), true, out var role) ? role : UserRole.Staff,
                IsActive = reader.GetInt32(5) == 1,
                CreatedAt = DateTime.TryParse(reader.GetString(6), out var dt) ? dt : DateTime.Now
            };
        }
    }
}
