
using System;
using MySql.Data.MySqlClient;

namespace Smart_Monitoring
{
    public static partial class Database
    {
        // The role of a user ("Admin" or "Caretaker"). Returns "" if the user is not found.
        public static string GetRole(int userId)
        {
            using (var conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT role FROM users WHERE id = @id LIMIT 1", conn))
                {
                    cmd.Parameters.AddWithValue("@id", userId);
                    object r = cmd.ExecuteScalar();
                    return r == null || r == DBNull.Value ? "" : Convert.ToString(r);
                }
            }
        }

        public static bool AddUser(string username, string email, string password, string role, out string error)
        {
            error = null;
            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(
                        "INSERT INTO users (username, email, password_hash, role) VALUES (@u, @e, @p, @r)", conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username.Trim());
                        cmd.Parameters.AddWithValue("@e", email.Trim());
                        cmd.Parameters.AddWithValue("@p", HashPassword(password));
                        cmd.Parameters.AddWithValue("@r", role);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                error = "That username or email is already used by another account.";
                return false;
            }
            catch (Exception ex)
            {
                error = "Database error: " + ex.Message;
                return false;
            }
        }

        // Changes the email and role. If newPassword is empty the password stays as it is.
        public static bool UpdateUser(int id, string email, string role, string newPassword, out string error)
        {
            error = null;
            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                {
                    conn.Open();
                    bool changePassword = !string.IsNullOrEmpty(newPassword);
                    string sql = "UPDATE users SET email = @e, role = @r" +
                                 (changePassword ? ", password_hash = @p" : "") + " WHERE id = @id";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@e", email.Trim());
                        cmd.Parameters.AddWithValue("@r", role);
                        if (changePassword) cmd.Parameters.AddWithValue("@p", HashPassword(newPassword));
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                error = "That email is already used by another account.";
                return false;
            }
            catch (Exception ex)
            {
                error = "Database error: " + ex.Message;
                return false;
            }
        }

        // Deletes the account (and any password reset codes it has).
        // Records the user saved earlier stay, but their "Recorded by" becomes empty.
        public static bool DeleteUser(int id, out string error)
        {
            error = null;
            try
            {
                using (var conn = new MySqlConnection(ConnStr))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("DELETE FROM password_resets WHERE user_id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = new MySqlCommand("DELETE FROM users WHERE id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        if (cmd.ExecuteNonQuery() == 0) { error = "That account no longer exists."; return false; }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                error = "Database error: " + ex.Message;
                return false;
            }
        }
    }
}
