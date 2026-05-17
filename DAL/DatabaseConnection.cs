using System;
// DAL/DatabaseConnection.cs
// Singleton connection manager for MySQL

using MySql.Data.MySqlClient;


// DAL/DatabaseConnection.cs

namespace Antique_Collection_System.DAL
{
    public sealed class DatabaseConnection
    {
        // ── Singleton ──────────────────────────────────────────────────────
        private static DatabaseConnection? _instance;
        private static readonly object _lock = new();

        public static DatabaseConnection Instance
        {
            get
            {
                lock (_lock)
                {
                    _instance ??= new DatabaseConnection();
                    return _instance;
                }
            }
        }

        // ── Change these to match your MySQL setup ─────────────────────────
        private const string HOST = "127.0.0.1";
        private const int PORT = 3306;
        private const string DATABASE = "antique_db";
        private const string USER = "root";
        private const string PASSWORD = "353489494r";   // ← your MySQL root password here

        private readonly string _connString;

        private DatabaseConnection()
        {
            var builder = new MySqlConnectionStringBuilder();
            builder.Server = HOST;
            builder.Port = (uint)PORT;
            builder.Database = DATABASE;
            builder.UserID = USER;
            builder.Password = PASSWORD;
            builder.CharacterSet = "utf8mb4";
            builder.ConnectionTimeout = 10;
            builder.SslMode = MySqlSslMode.Disabled;
            builder.AllowPublicKeyRetrieval = true;

            _connString = builder.ToString();
        }

        /// <summary>Opens and returns a new connection (caller must dispose).</summary>
        public MySqlConnection GetConnection()
        {
            var conn = new MySqlConnection(_connString);
            conn.Open();
            return conn;
        }

        /// <summary>Quick connectivity test — returns true if reachable.</summary>
        public bool TestConnection()
        {
            try
            {
                using var conn = GetConnection();
                return conn.State == System.Data.ConnectionState.Open;
            }
            catch { return false; }
        }
    }
}