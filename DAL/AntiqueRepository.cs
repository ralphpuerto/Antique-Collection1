// DAL/AntiqueRepository.cs

using Antique_Collection_System.DAL;
using Antique_Collection_System.Models;
using MySql.Data.MySqlClient;

namespace Antique_Collection_System.DAL
{
    public class AntiqueRepository
    {
        private readonly DatabaseConnection _db = DatabaseConnection.Instance;

        /// <summary>Returns all available antiques, optionally filtered by search term.</summary>
        public List<Antique> GetAll(string search = "")
        {
            var list = new List<Antique>();

            string sql = @"
                SELECT antique_id, item_name, category, origin, era, description,
                       condition_tag, price, quantity, received_at, updated_at, is_available
                FROM   antiques
                WHERE  is_available = 1
                  AND  (@search = '' OR item_name LIKE @search OR category LIKE @search OR origin LIKE @search)
                ORDER  BY item_name;";

            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@search", string.IsNullOrWhiteSpace(search) ? "" : $"%{search}%");

            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(Map(rdr));

            return list;
        }

        /// <summary>Returns a single antique by ID.</summary>
        public Antique? GetById(int id)
        {
            const string sql = @"
                SELECT antique_id, item_name, category, origin, era, description,
                       condition_tag, price, quantity, received_at, updated_at, is_available
                FROM   antiques
                WHERE  antique_id = @id;";

            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var rdr = cmd.ExecuteReader();
            return rdr.Read() ? Map(rdr) : null;
        }

        /// <summary>Inserts a new antique. Returns the new ID.</summary>
        public int Add(Antique a)
        {
            const string sql = @"
                INSERT INTO antiques
                    (item_name, category, origin, era, description, condition_tag, price, quantity)
                VALUES
                    (@name, @cat, @origin, @era, @desc, @cond, @price, @qty);
                SELECT LAST_INSERT_ID();";

            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            Bind(cmd, a);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        /// <summary>Updates an existing antique. Returns true on success.</summary>
        public bool Update(Antique a)
        {
            const string sql = @"
                UPDATE antiques
                SET    item_name     = @name,
                       category      = @cat,
                       origin        = @origin,
                       era           = @era,
                       description   = @desc,
                       condition_tag = @cond,
                       price         = @price,
                       quantity      = @qty,
                       updated_at    = NOW()
                WHERE  antique_id = @id;";

            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            Bind(cmd, a);
            cmd.Parameters.AddWithValue("@id", a.AntiqueId);
            return cmd.ExecuteNonQuery() > 0;
        }

        /// <summary>Hard-deletes an antique record.</summary>
        public bool Delete(int id)
        {
            const string sql = "DELETE FROM antiques WHERE antique_id = @id;";
            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private static void Bind(MySqlCommand cmd, Antique a)
        {
            cmd.Parameters.AddWithValue("@name", a.ItemName);
            cmd.Parameters.AddWithValue("@cat", a.Category);
            cmd.Parameters.AddWithValue("@origin", a.Origin);
            cmd.Parameters.AddWithValue("@era", a.Era);
            cmd.Parameters.AddWithValue("@desc", a.Description);
            cmd.Parameters.AddWithValue("@cond", a.ConditionTag);
            cmd.Parameters.AddWithValue("@price", a.Price);
            cmd.Parameters.AddWithValue("@qty", a.Quantity);
        }

        private static Antique Map(MySqlDataReader rdr) => new()
        {
            AntiqueId = rdr.GetInt32("antique_id"),
            ItemName = rdr.GetString("item_name"),
            Category = rdr.GetString("category"),
            Origin = rdr.IsDBNull(rdr.GetOrdinal("origin")) ? "" : rdr.GetString("origin"),
            Era = rdr.IsDBNull(rdr.GetOrdinal("era")) ? "" : rdr.GetString("era"),
            Description = rdr.IsDBNull(rdr.GetOrdinal("description")) ? "" : rdr.GetString("description"),
            ConditionTag = rdr.GetString("condition_tag"),
            Price = rdr.GetDecimal("price"),
            Quantity = rdr.GetInt32("quantity"),
            ReceivedAt = rdr.GetDateTime("received_at"),
            UpdatedAt = rdr.GetDateTime("updated_at"),
            IsAvailable = rdr.GetBoolean("is_available")
        };
    }
}