using Antique_Collection_System.DAL;
using Antique_Collection_System.Models;
// DAL/SaleRepository.cs
using Antique_Collection_System;
using MySql.Data.MySqlClient;
using Antique_Collection_System.Models;
using System;

namespace Antique_Collection_System.DAL
{
    public class SaleRepository
    {
        private readonly DatabaseConnection _db = DatabaseConnection.Instance;

        /// <summary>Records a new sale and decrements antique quantity.</summary>
        public bool RecordSale(Sale sale)
        {
            using var conn = _db.GetConnection();
            using var tx = conn.BeginTransaction();
            try
            {
                // 1) Insert sale record
                const string insertSql = @"
                    INSERT INTO sales (antique_id, antique_name, qty_sold, unit_price, customer_name, sold_by)
                    VALUES (@aid, @aname, @qty, @price, @cust, @soldby);";

                using var ins = new MySqlCommand(insertSql, conn, tx);
                ins.Parameters.AddWithValue("@aid", sale.AntiqueId);
                ins.Parameters.AddWithValue("@aname", sale.AntiqueName);
                ins.Parameters.AddWithValue("@qty", sale.QtySold);
                ins.Parameters.AddWithValue("@price", sale.UnitPrice);
                ins.Parameters.AddWithValue("@cust", sale.CustomerName);
                ins.Parameters.AddWithValue("@soldby", sale.SoldBy.HasValue ? (object)sale.SoldBy.Value : DBNull.Value);
                ins.ExecuteNonQuery();

                // 2) Reduce antique stock
                const string stockSql = @"
                    UPDATE antiques
                    SET    quantity     = GREATEST(0, quantity - @qty),
                           is_available = IF(quantity - @qty <= 0, 0, 1)
                    WHERE  antique_id   = @aid;";

                using var upd = new MySqlCommand(stockSql, conn, tx);
                upd.Parameters.AddWithValue("@qty", sale.QtySold);
                upd.Parameters.AddWithValue("@aid", sale.AntiqueId);
                upd.ExecuteNonQuery();

                tx.Commit();
                return true;
            }
            catch
            {
                tx.Rollback();
                return false;
            }
        }

        /// <summary>All sales with optional date range filter.</summary>
        public List<Sale> GetSales(DateTime? from = null, DateTime? to = null)
        {
            var list = new List<Sale>();

            string sql = @"
                SELECT s.*, u.full_name AS sold_by_name
                FROM   sales s
                LEFT JOIN users u ON s.sold_by = u.user_id
                WHERE  (@from IS NULL OR DATE(s.sold_at) >= @from)
                  AND  (@to   IS NULL OR DATE(s.sold_at) <= @to)
                ORDER  BY s.sold_at DESC;";

            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@from", from.HasValue ? (object)from.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@to", to.HasValue ? (object)to.Value.Date : DBNull.Value);

            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new Sale
                {
                    SaleId = rdr.GetInt32("sale_id"),
                    AntiqueId = rdr.GetInt32("antique_id"),
                    AntiqueName = rdr.GetString("antique_name"),
                    QtySold = rdr.GetInt32("qty_sold"),
                    UnitPrice = rdr.GetDecimal("unit_price"),
                    CustomerName = rdr.IsDBNull(rdr.GetOrdinal("customer_name")) ? "" : rdr.GetString("customer_name"),
                    SoldBy = rdr.IsDBNull(rdr.GetOrdinal("sold_by")) ? null : rdr.GetInt32("sold_by"),
                    SoldByName = rdr.IsDBNull(rdr.GetOrdinal("sold_by_name")) ? "" : rdr.GetString("sold_by_name"),
                    SoldAt = rdr.GetDateTime("sold_at")
                });
            }
            return list;
        }

        /// <summary>Returns grand total of all sales (or within date range).</summary>
        public decimal GetTotalRevenue(DateTime? from = null, DateTime? to = null)
        {
            const string sql = @"
                SELECT COALESCE(SUM(total_price),0)
                FROM   sales
                WHERE  (@from IS NULL OR DATE(sold_at) >= @from)
                  AND  (@to   IS NULL OR DATE(sold_at) <= @to);";

            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@from", from.HasValue ? (object)from.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@to", to.HasValue ? (object)to.Value.Date : DBNull.Value);
            return Convert.ToDecimal(cmd.ExecuteScalar());
        }
    }
}