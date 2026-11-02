/*
 * ---------------------------------------------------------------
 * Run this SQL once in phpMyAdmin (with the brooding database selected)
 * ---------------------------------------------------------------
 *
 * CREATE TABLE IF NOT EXISTS rooms (
 *     room_id   INT AUTO_INCREMENT PRIMARY KEY,
 *     room_name VARCHAR(50) NOT NULL UNIQUE
 * );
 *
 * Optional: make batches.room_id point to a real room, so a batch
 * can't be saved with a room that doesn't exist:
 *
 * ALTER TABLE batches
 *     ADD CONSTRAINT fk_batches_room
 *     FOREIGN KEY (room_id) REFERENCES rooms(room_id);
 */

using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace Smart_Monitoring
{
    public static partial class Database
    {
        // Adds a room. Returns the new room_id, or 0 if it failed.
        public static int AddRoom(string roomName, out string error)
        {
            error = null;
            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(
                        "INSERT INTO rooms (room_name) VALUES (@n)", conn))
                    {
                        cmd.Parameters.AddWithValue("@n", roomName.Trim());
                        cmd.ExecuteNonQuery();
                        return (int)cmd.LastInsertedId;
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062)   // duplicate name
            {
                error = "That room already exists.";
                return 0;
            }
            catch (Exception ex)
            {
                error = "Database error: " + ex.Message;
                return 0;
            }
        }

        // Gets all rooms (room_id, room_name) for a ComboBox or grid.
        public static DataTable GetRooms(out string error)
        {
            error = null;
            var table = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                using (var adapter = new MySqlDataAdapter(
                    "SELECT room_id, room_name FROM rooms ORDER BY room_name", conn))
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

        // Finds a room by name. If it doesn't exist yet, creates it.
        // Returns the room_id either way, or 0 if it failed.
        public static int GetOrCreateRoom(string roomName, out string error)
        {
            error = null;

            roomName = (roomName ?? "").Trim();
            if (roomName.Length == 0)
            {
                error = "Please enter or choose a room.";
                return 0;
            }

            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                {
                    conn.Open();

                    int id = FindRoom(conn, roomName);
                    if (id > 0) return id;                 // already exists

                    try
                    {
                        using (var cmd = new MySqlCommand(
                            "INSERT INTO rooms (room_name) VALUES (@n)", conn))
                        {
                            cmd.Parameters.AddWithValue("@n", roomName);
                            cmd.ExecuteNonQuery();
                            return (int)cmd.LastInsertedId;   // new room
                        }
                    }
                    catch (MySqlException ex) when (ex.Number == 1062)
                    {
                        return FindRoom(conn, roomName);      // someone added it a moment ago
                    }
                }
            }
            catch (Exception ex)
            {
                error = "Database error: " + ex.Message;
                return 0;
            }
        }

        private static int FindRoom(MySqlConnection conn, string roomName)
        {
            using (var cmd = new MySqlCommand(
                "SELECT room_id FROM rooms WHERE room_name = @n LIMIT 1", conn))
            {
                cmd.Parameters.AddWithValue("@n", roomName);
                object r = cmd.ExecuteScalar();
                return r == null ? 0 : Convert.ToInt32(r);
            }
        }
    }
}
