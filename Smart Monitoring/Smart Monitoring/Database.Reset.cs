

using System;
using System.Security.Cryptography;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MySql.Data.MySqlClient;

namespace Smart_Monitoring
{
public static partial class Database
{
    
    public static string CreateResetCode(string email, out string error)
    {
        error = null;
        try
        {
            using (var conn = new MySqlConnection(ConnStr))
            {
                conn.Open();

                // find the user
                int userId;
                using (var cmd = new MySqlCommand("SELECT id FROM users WHERE email = @e LIMIT 1", conn))
                {
                    cmd.Parameters.AddWithValue("@e", email.Trim());
                    object r = cmd.ExecuteScalar();
                    if (r == null) return null;            // unknown email: stay silent
                    userId = Convert.ToInt32(r);
                }

                // 60 second cooldown between codes
                using (var cmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM password_resets " +
                    "WHERE user_id = @id AND created_at > (NOW() - INTERVAL 60 SECOND)", conn))
                {
                    cmd.Parameters.AddWithValue("@id", userId);
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0) return null;
                }

                // remove any older codes for this user
                using (var cmd = new MySqlCommand("DELETE FROM password_resets WHERE user_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.ExecuteNonQuery();
                }

                // make a random 6-digit code
                byte[] b = new byte[4];
                using (var rng = RandomNumberGenerator.Create())
                    rng.GetBytes(b);
                string code = (BitConverter.ToUInt32(b, 0) % 1000000).ToString("D6");

                // store only the HASH of the code, valid for 10 minutes
                using (var cmd = new MySqlCommand(
                    "INSERT INTO password_resets (user_id, code_hash, expires_at) " +
                    "VALUES (@id, @h, DATE_ADD(NOW(), INTERVAL 10 MINUTE))", conn))
                {
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.Parameters.AddWithValue("@h", HashPassword(code));
                    cmd.ExecuteNonQuery();
                }

                return code;
            }
        }
        catch (Exception ex)
        {
            error = "Database error: " + ex.Message;
            return null;
        }
    }

    // ------------------------------------------------------------------
    // Step 2: check the code and set the new password
    // ------------------------------------------------------------------
    public static bool ResetPassword(string email, string code, string newPassword, out string error)
    {
        error = null;
        const string badCode = "Invalid or expired code.";

        try
        {
            using (var conn = new MySqlConnection(ConnStr))
            {
                conn.Open();

                int userId, resetId, attempts;
                string codeHash;

                // latest, unexpired code for this email
                using (var cmd = new MySqlCommand(
                    "SELECT u.id, r.id, r.code_hash, r.attempts " +
                    "FROM users u JOIN password_resets r ON r.user_id = u.id " +
                    "WHERE u.email = @e AND r.expires_at > NOW() " +
                    "ORDER BY r.id DESC LIMIT 1", conn))
                {
                    cmd.Parameters.AddWithValue("@e", email.Trim());
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) { error = badCode; return false; }
                        userId   = rd.GetInt32(0);
                        resetId  = rd.GetInt32(1);
                        codeHash = rd.GetString(2);
                        attempts = rd.GetInt32(3);
                    }
                }

                // too many wrong guesses: burn the code
                if (attempts >= 5)
                {
                    Run(conn, "DELETE FROM password_resets WHERE id = @id", ("@id", resetId));
                    error = "Too many wrong attempts. Please request a new code.";
                    return false;
                }

                // wrong code: count the attempt
                if (!VerifyPassword(code.Trim(), codeHash))
                {
                    Run(conn, "UPDATE password_resets SET attempts = attempts + 1 WHERE id = @id", ("@id", resetId));
                    error = badCode;
                    return false;
                }

                // correct code: save the new password and delete the used code
                Run(conn, "UPDATE users SET password_hash = @p WHERE id = @id",
                    ("@p", HashPassword(newPassword)), ("@id", userId));
                Run(conn, "DELETE FROM password_resets WHERE user_id = @id", ("@id", userId));

                return true;
            }
        }
        catch (Exception ex)
        {
            error = "Database error: " + ex.Message;
            return false;
        }
    }

    // small helper to run a parameterised command
    private static void Run(MySqlConnection conn, string sql, params (string name, object value)[] args)
    {
        using (var cmd = new MySqlCommand(sql, conn))
        {
            foreach (var a in args)
                cmd.Parameters.AddWithValue(a.name, a.value);
            cmd.ExecuteNonQuery();
        }
    }
}

// ----------------------------------------------------------------------
// Sends the code by email using a Gmail account (via the MailKit package).
//
// Setup (one time):
//  1. Install the NuGet package "MailKit".
//  2. Turn on 2-Step Verification for the Gmail account.
//  3. Create an App password at https://myaccount.google.com/apppasswords
//  4. Put your Gmail address and that app password below.
//     Do NOT use your normal Gmail password, it will be rejected.
// ----------------------------------------------------------------------
public static class EmailService
{
    private const string SenderEmail = "abdukaliudin08@gmail.com";
    private const string AppPassword = "uuhx xvvg mdqo kcxo";
    public static void SendCode(string toEmail, string code)
    {
        var msg = new MimeMessage();
        msg.From.Add(new MailboxAddress("Smart Monitoring", SenderEmail));
        msg.To.Add(MailboxAddress.Parse(toEmail));
        msg.Subject = "Your password reset code";
        msg.Body = new TextPart("plain")
        {
            Text =
                "Your verification code is: " + code + "\n\n" +
                "It expires in 10 minutes.\n" +
                "If you didn't ask to reset your password, you can ignore this email."
        };
        using (var client = new MailKit.Net.Smtp.SmtpClient())
        {
            client.Timeout = 20000;   // 20 seconds
            // port 465 with SSL from the start (try 587 + StartTls if 465 is blocked)
            client.Connect("smtp.gmail.com", 465, SecureSocketOptions.SslOnConnect);
            client.Authenticate(SenderEmail, AppPassword.Replace(" ", ""));
            client.Send(msg);
            client.Disconnect(true);
        }
    }
}
}
