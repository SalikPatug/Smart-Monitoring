

using System;
using System.Security.Cryptography;
using System.Windows.Forms;
using MySql.Data.MySqlClient;   

namespace Smart_Monitoring
{
public static partial class Database
{
    // XAMPP defaults: user "root", empty password, port 3306
    private const string ConnStr =
        "Server=localhost;Port=3307;Database=brooding;Uid=root;Pwd=;";

    // ------------------------- your existing method (kept) -------------------------
    public static MySqlConnection ConnectDB()
    {
        try
        {
            MySqlConnection con = new MySqlConnection("DataSource=127.0.0.1; port=3307; database=brooding; username=root; password=;");
            con.Open();
            //MessageBox.Show("Connection successfully conected");
            return con;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.ToString());
            return null;
        }
    }
      
        // ------------------------- Register -------------------------
        public static bool Register(string username, string email, string password, out string error)
    {
        error = null;
        try
        {
            using (var conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                const string sql =
                    "INSERT INTO users (username, email, password_hash) VALUES (@u, @e, @p)";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username.Trim());
                    cmd.Parameters.AddWithValue("@e", email.Trim());
                    cmd.Parameters.AddWithValue("@p", HashPassword(password));
                    cmd.ExecuteNonQuery();
                }
            }
            return true;
        }
        catch (MySqlException ex) when (ex.Number == 1062)   // duplicate entry
        {
            error = "That username or email is already registered.";
            return false;
        }
        catch (Exception ex)
        {
            error = "Database error: " + ex.Message;
            return false;
        }
    }
     
        // ------------------------- Login -------------------------
        public static bool Login(string username, string password, out string error)
    {
        error = null;
        try
        {
            using (var conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                const string sql = "SELECT id, password_hash FROM users WHERE BINARY username = @u LIMIT 1";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username.Trim());

                    using (var rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read() || !VerifyPassword(password, rd.GetString(1)))
                        {
                            error = "Wrong username or password.";
                            return false;
                        }

                        // remember who logged in (used as care_id when saving batches)
                        Session.UserId = rd.GetInt32(0);
                        return true;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            error = "Database error: " + ex.Message;
            return false;
        }
    }

    // ------------------------- Password hashing (PBKDF2) -------------------------
    private const int Iterations = 100000;

    private static string HashPassword(string password)
    {
        byte[] salt = new byte[16];
        using (var rng = RandomNumberGenerator.Create())
            rng.GetBytes(salt);

        byte[] hash;
        using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            hash = pbkdf2.GetBytes(32);

        return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
    }

    private static bool VerifyPassword(string password, string stored)
    {
        string[] parts = stored.Split(':');
        if (parts.Length != 2) return false;

        byte[] salt = Convert.FromBase64String(parts[0]);
        byte[] expected = Convert.FromBase64String(parts[1]);

        byte[] actual;
        using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            actual = pbkdf2.GetBytes(32);

        // constant-time comparison
        int diff = 0;
        for (int i = 0; i < expected.Length; i++)
            diff |= expected[i] ^ actual[i];
        return diff == 0;
    }
}
}
