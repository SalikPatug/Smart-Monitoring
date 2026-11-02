using System;
using System.Linq;
using System.Windows.Forms;

namespace Smart_Monitoring
{
    public static class Session
    {
        // who is logged in (use this anywhere in your app)
        public static string Username { get; set; }

        // the logged-in user's id from the users table (saved as care_id)
        public static int UserId { get; set; }

        // true while a logout is in progress
        public static bool LoggingOut { get; set; }

        public static bool IsLoggedIn => !string.IsNullOrEmpty(Username);

        // Call this from any logout button
        public static void Logout()
        {
            var result = MessageBox.Show("Are you sure you want to log out?",
                                         "Log out",
                                         MessageBoxButtons.YesNo,
                                         MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            LoggingOut = true;

            // close every open form except the login form
            foreach (Form f in Application.OpenForms.Cast<Form>().ToList())
            {
                if (!(f is AuthForm))
                    f.Close();
            }
        }

        public static void Clear()
        {
            Username = null;
            UserId = 0;
            LoggingOut = false;
        }
    }
}
