/*
 * ---------------------------------------------------------------
 * Only run this if you do NOT have a chbatch table yet.
 * (If you already have one, make sure batch_id is AUTO_INCREMENT.)
 * ---------------------------------------------------------------
 *
 * CREATE TABLE IF NOT EXISTS chbatch (
 *     batch_id     INT AUTO_INCREMENT PRIMARY KEY,
 *     breed        VARCHAR(100) NOT NULL,
 *     age          INT NOT NULL,
 *     date_arrival DATE NOT NULL,
 *     `count`      INT NOT NULL,
 *     supplier     VARCHAR(100) NOT NULL,
 *     care_id      INT NOT NULL,
 *     room_id      INT NOT NULL
 * );
 *
 * If your batch_id already exists but is not auto-increment, run:
 *     ALTER TABLE chbatch MODIFY batch_id INT NOT NULL AUTO_INCREMENT;
 */

using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace Smart_Monitoring
{
    public static partial class Database
    {
        // The name of your batch table. Change it here and every screen follows.
        public const string BatchTable = "chbatch";

        // Saves one batch. batch_id is created by MySQL (auto-increment)
        // and care_id is the user who is logged in.
        // Returns the new batch_id, or 0 if saving failed.
        public static int SaveBatch(string breed, int age, DateTime dateArrival,
                                    int count, string supplier, int roomId,
                                    out string error)
        {
            error = null;

            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                {
                    conn.Open();

                    // make sure we know who is logged in (care_id)
                    if (!EnsureUserId(conn))
                    {
                        error = "You must be logged in to save a batch. " +
                                "(Session.UserId = " + Session.UserId +
                                ", Session.Username = '" + Session.Username + "')";
                        return 0;
                    }

                    const string sql =
                        "INSERT INTO " + BatchTable + " " +
                        "(breed, age, date_arrival, `count`, supplier, care_id, room_id) " +
                        "VALUES (@breed, @age, @date, @count, @supplier, @care, @room)";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@breed", breed.Trim());
                        cmd.Parameters.AddWithValue("@age", age);
                        cmd.Parameters.AddWithValue("@date", dateArrival.Date);
                        cmd.Parameters.AddWithValue("@count", count);
                        cmd.Parameters.AddWithValue("@supplier", supplier.Trim());
                        cmd.Parameters.AddWithValue("@care", Session.UserId);   // logged-in user
                        cmd.Parameters.AddWithValue("@room", roomId);
                        cmd.ExecuteNonQuery();

                        return (int)cmd.LastInsertedId;   // the new batch_id
                    }
                }
            }
            catch (Exception ex)
            {
                error = "Database error: " + ex.Message;
                return 0;
            }
        }

        // Updates an existing batch (batch_id and care_id stay as they were).
        // Returns true if the batch was found and saved.
        public static bool UpdateBatch(int batchId, string breed, int age, DateTime dateArrival,
                                       int count, string supplier, int roomId,
                                       out string error)
        {
            error = null;
            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                {
                    conn.Open();

                    const string sql =
                        "UPDATE " + BatchTable + " SET " +
                        "breed = @breed, age = @age, date_arrival = @date, " +
                        "`count` = @count, supplier = @supplier, room_id = @room " +
                        "WHERE batch_id = @id";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@breed", breed.Trim());
                        cmd.Parameters.AddWithValue("@age", age);
                        cmd.Parameters.AddWithValue("@date", dateArrival.Date);
                        cmd.Parameters.AddWithValue("@count", count);
                        cmd.Parameters.AddWithValue("@supplier", supplier.Trim());
                        cmd.Parameters.AddWithValue("@room", roomId);
                        cmd.Parameters.AddWithValue("@id", batchId);

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            error = "That batch no longer exists.";
                            return false;
                        }
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                error = "Database error: " + ex.Message;
                return false;
            }
        }

        // Deletes a batch AND everything recorded for it (feeding, monitoring, mortality, health,
        // sensor readings, snapshots). All or nothing: if anything fails, nothing is deleted.
        public static bool DeleteBatch(int batchId, out string error)
        {
            error = null;
            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                {
                    conn.Open();
                    using (var tx = conn.BeginTransaction())
                    {
                        foreach (string table in new[] { "feeding_records", "daily_monitoring", "mortality_records",
                                                         "health_records", "sensor_readings", "snapshots" })
                        {
                            using (var cmd = new MySqlCommand("DELETE FROM " + table + " WHERE batch_id = @id", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@id", batchId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        int removed;
                        using (var cmd = new MySqlCommand("DELETE FROM " + BatchTable + " WHERE batch_id = @id", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", batchId);
                            removed = cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                        if (removed == 0) { error = "That batch no longer exists."; return false; }
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                error = "Database error: " + ex.Message;
                return false;
            }
        }

        // Uses Session.UserId if it is set. If not, but we know the username,
        // look the id up in the users table.
        private static bool EnsureUserId(MySqlConnection conn)
        {
            if (Session.UserId > 0) return true;
            if (string.IsNullOrWhiteSpace(Session.Username)) return false;

            using (var cmd = new MySqlCommand(
                "SELECT id FROM users WHERE BINARY username = @u LIMIT 1", conn))
            {
                cmd.Parameters.AddWithValue("@u", Session.Username.Trim());
                object r = cmd.ExecuteScalar();
                if (r == null) return false;

                Session.UserId = Convert.ToInt32(r);
                return true;
            }
        }

        // Gets all batches for a grid, showing the room name and the
        // name of the user who added it instead of the id numbers.
        public static DataTable GetBatches(out string error)
        {
            error = null;
            var table = new DataTable();
            try
            {
                const string sql =
                    "SELECT b.batch_id AS `Batch ID`, " +
                    "       b.breed AS `Breed`, " +
                    "       b.age AS `Age`, " +
                    "       DATE_FORMAT(b.date_arrival, '%Y-%m-%d') AS `Date Arrival`, " +
                    "       b.`count` AS `Count`, " +
                    "       b.supplier AS `Supplier`, " +
                    "       r.room_name AS `Room`, " +
                    "       u.username AS `Care By` " +
                    "FROM " + BatchTable + " b " +
                    "LEFT JOIN rooms r ON r.room_id = b.room_id " +
                    "LEFT JOIN users u ON u.id = b.care_id " +
                    "ORDER BY b.batch_id DESC";

                using (var conn = new MySqlConnection(ConnStr))
                using (var adapter = new MySqlDataAdapter(sql, conn))
                {
                    adapter.Fill(table);
                }
            }
            catch (Exception ex)
            {
                error = "Database error: " + ex.Message;
            }
            return table;
        }
    }
}
