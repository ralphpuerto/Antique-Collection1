using Antique_Collection_System.DAL;
using Antique_Collection_System.Models;
using MySql.Data.MySqlClient;
using Antique_Collection_System.Models;
using System;
// DAL/UserRepository.cs

using System.Security.Cryptography;
using System.Text;

namespace Antique_Collection_System.DAL
{
    /// <summary>
    /// Handles all database operations related to users and authentication.
    /// </summary>
    public class UserRepository
    {
        private readonly DatabaseConnection _db = DatabaseConnection.Instance;

        // ── Authentication ────────────────────────────────────────────────────

        /// <summary>Validates credentials. Returns the User object or null.</summary>
        public User? Login(string username, string plainPassword)
        {
            string hashed = HashPassword(plainPassword);

            const string sql = @"
                SELECT user_id, username, full_name, role, is_active, created_at
                FROM   users
                WHERE  username = @u AND password = @p AND is_active = 1
                LIMIT  1;";

            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", hashed);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return MapUser(reader);
        }

        // ── CRUD ──────────────────────────────────────────────────────────────

        public List<User> GetAll()
        {
            var list = new List<User>();
            const string sql = "SELECT user_id, username, full_name, role, is_active, created_at FROM users ORDER BY full_name;";

            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read()) list.Add(MapUser(rdr));
            return list;
        }

        public bool AddUser(string username, string plainPassword, string fullName, string role)
        {
            const string sql = @"
                INSERT INTO users (username, password, full_name, role)
                VALUES (@u, @p, @f, @r);";

            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", HashPassword(plainPassword));
            cmd.Parameters.AddWithValue("@f", fullName);
            cmd.Parameters.AddWithValue("@r", role);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool ChangePassword(int userId, string newPlain)
        {
            const string sql = "UPDATE users SET password = @p WHERE user_id = @id;";
            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@p", HashPassword(newPlain));
            cmd.Parameters.AddWithValue("@id", userId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool SetActive(int userId, bool active)
        {
            const string sql = "UPDATE users SET is_active = @a WHERE user_id = @id;";
            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@a", active ? 1 : 0);
            cmd.Parameters.AddWithValue("@id", userId);
            return cmd.ExecuteNonQuery() > 0;
        }

        // ── Activity Logging ──────────────────────────────────────────────────

        public void Log(int? userId, string action, string details = "")
        {
            const string sql = "INSERT INTO activity_log (user_id, action, details) VALUES (@u, @a, @d);";
            try
            {
                using var conn = _db.GetConnection();
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@u", userId.HasValue ? (object)userId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@a", action);
                cmd.Parameters.AddWithValue("@d", details);
                cmd.ExecuteNonQuery();
            }
            catch { /* logging must never crash the app */ }
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private static string HashPassword(string plain)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(plain));
            return Convert.ToHexString(bytes).ToLower();
        }

        private static User MapUser(MySqlDataReader r) => new()
        {
            UserId = r.GetInt32("user_id"),
            Username = r.GetString("username"),
            FullName = r.GetString("full_name"),
            Role = r.GetString("role"),
            IsActive = r.GetBoolean("is_active"),
            CreatedAt = r.GetDateTime("created_at")
        };
    }
}