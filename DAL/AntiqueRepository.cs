using Antique_Collection_System;
using Antique_Collection_System.Models;
// DAL/AntiqueRepository.cs

using MySql.Data.MySqlClient;
using System;
using Antique_Collection_System.DAL;

namespace Antique_Collection_System.DAL
{
    /// <summary>
    /// All CRUD operations for the antiques table.
    /// </summary>
    public class AntiqueRepository
    {
        private readonly DatabaseConnection _db = DatabaseConnection.Instance;

        // ── READ ──────────────────────────────────────────────────────────────

        /// <summary>Returns all available antiques (with optional search filter).</summary>
        public List<Antique> GetAll(string searchTerm = "", string category = "")
        {
            var list = new List<Antique>();

            string sql = @"
                SELECT a.*, u.full_name AS received_by_name
                FROM   antiques a
                LEFT JOIN users u ON a.received_by = u.user_id
                WHERE  a.is_available = 1
                  AND  (@search = '' OR a.item_name  LIKE @sLike
                                     OR a.category   LIKE @sLike
                                     OR a.origin     LIKE @sLike
                                     OR a.era        LIKE @sLike)
                  AND  (@cat = '' OR a.category = @cat)
                ORDER  BY a.received_at DESC;";

            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@search", searchTerm);
            cmd.Parameters.AddWithValue("@sLike", $"%{searchTerm}%");
            cmd.Parameters.AddWithValue("@cat", category);

            using var rdr = cmd.ExecuteReader();
            while (rdr.Read()) list.Add(MapAntique(rdr, includeImage: false));
            return list;
        }

        /// <summary>Returns full detail including image bytes.</summary>
        public Antique? GetById(int id)
        {
            const string sql = @"
                SELECT a.*, u.full_name AS received_by_name
                FROM   antiques a
                LEFT JOIN users u ON a.received_by = u.user_id
                WHERE  a.antique_id = @id LIMIT 1;";

            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var rdr = cmd.ExecuteReader();
            return rdr.Read() ? MapAntique(rdr, includeImage: true) : null;
        }

        public List<string> GetCategories()
        {
            var cats = new List<string> { "" };
            const string sql = "SELECT DISTINCT category FROM antiques WHERE is_available=1 ORDER BY category;";
            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read()) cats.Add(rdr.GetString(0));
            return cats;
        }

        // ── CREATE ────────────────────────────────────────────────────────────

        /// <summary>Inserts a new antique. Returns the new antique_id.</summary>
        public int Add(Antique a)
        {
            const string sql = @"
                INSERT INTO antiques
                    (item_name, category, origin, era, description,
                     condition_tag, price, quantity, image_data, image_type, received_by)
                VALUES
                    (@name, @cat, @origin, @era, @desc,
                     @cond, @price, @qty, @img, @imgtype, @rcvBy);
                SELECT LAST_INSERT_ID();";

            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            BindParams(cmd, a);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // ── UPDATE ────────────────────────────────────────────────────────────

        public bool Update(Antique a)
        {
            const string sql = @"
                UPDATE antiques SET
                    item_name     = @name,
                    category      = @cat,
                    origin        = @origin,
                    era           = @era,
                    description   = @desc,
                    condition_tag = @cond,
                    price         = @price,
                    quantity      = @qty,
                    image_data    = COALESCE(@img, image_data),
                    image_type    = COALESCE(@imgtype, image_type)
                WHERE antique_id  = @id;";

            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            BindParams(cmd, a);
            cmd.Parameters.AddWithValue("@id", a.AntiqueId);
            return cmd.ExecuteNonQuery() > 0;
        }

        // ── DELETE (mark as sold / unavailable) ───────────────────────────────

        public bool MarkSold(int antiqueId, int qtySold)
        {
            // Decrease quantity; if it reaches 0 → mark unavailable
            const string sql = @"
                UPDATE antiques
                SET    quantity    = GREATEST(0, quantity - @qty),
                       is_available = IF(quantity - @qty <= 0, 0, 1)
                WHERE  antique_id  = @id;";

            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@qty", qtySold);
            cmd.Parameters.AddWithValue("@id", antiqueId);
            return cmd.ExecuteNonQuery() > 0;
        }

        /// <summary>Hard delete — Admin only.</summary>
        public bool Delete(int antiqueId)
        {
            const string sql = "DELETE FROM antiques WHERE antique_id = @id;";
            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", antiqueId);
            return cmd.ExecuteNonQuery() > 0;
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private static void BindParams(MySqlCommand cmd, Antique a)
        {
            cmd.Parameters.AddWithValue("@name", a.ItemName);
            cmd.Parameters.AddWithValue("@cat", a.Category);
            cmd.Parameters.AddWithValue("@origin", a.Origin);
            cmd.Parameters.AddWithValue("@era", a.Era);
            cmd.Parameters.AddWithValue("@desc", a.Description);
            cmd.Parameters.AddWithValue("@cond", a.ConditionTag);
            cmd.Parameters.AddWithValue("@price", a.Price);
            cmd.Parameters.AddWithValue("@qty", a.Quantity);
            cmd.Parameters.AddWithValue("@rcvBy", a.ReceivedBy.HasValue ? (object)a.ReceivedBy.Value : DBNull.Value);

            if (a.ImageData != null && a.ImageData.Length > 0)
            {
                cmd.Parameters.AddWithValue("@img", a.ImageData);
                cmd.Parameters.AddWithValue("@imgtype", a.ImageType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@img", DBNull.Value);
                cmd.Parameters.AddWithValue("@imgtype", DBNull.Value);
            }
        }

        private static Antique MapAntique(MySqlDataReader r, bool includeImage)
        {
            var a = new Antique
            {
                AntiqueId = r.GetInt32("antique_id"),
                ItemName = r.GetString("item_name"),
                Category = r.GetString("category"),
                Origin = r.IsDBNull(r.GetOrdinal("origin")) ? "" : r.GetString("origin"),
                Era = r.IsDBNull(r.GetOrdinal("era")) ? "" : r.GetString("era"),
                Description = r.IsDBNull(r.GetOrdinal("description")) ? "" : r.GetString("description"),
                ConditionTag = r.GetString("condition_tag"),
                Price = r.GetDecimal("price"),
                Quantity = r.GetInt32("quantity"),
                ImageType = r.IsDBNull(r.GetOrdinal("image_type")) ? "" : r.GetString("image_type"),
                ReceivedBy = r.IsDBNull(r.GetOrdinal("received_by")) ? null : r.GetInt32("received_by"),
                ReceivedByName = r.IsDBNull(r.GetOrdinal("received_by_name")) ? "" : r.GetString("received_by_name"),
                ReceivedAt = r.GetDateTime("received_at"),
                UpdatedAt = r.GetDateTime("updated_at"),
                IsAvailable = r.GetBoolean("is_available")
            };

            if (includeImage && !r.IsDBNull(r.GetOrdinal("image_data")))
                a.ImageData = (byte[])r["image_data"];

            return a;
        }
    }
}
