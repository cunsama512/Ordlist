using System;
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
