// Program.cs — Entry point

using Antique_Collection_System.Forms;
using Antique_Collection_System.DAL;
using Antique_Collection_System.Forms;

namespace Antique_Collection_System
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            // ── Test DB connection before opening UI ──────────────────────────
            if (!DatabaseConnection.Instance.TestConnection())
            {
                MessageBox.Show(
                    "Cannot connect to the MySQL database.\n\n" +
                    "Please ensure:\n" +
                    "• MySQL 8.0 Community Server is running\n" +
                    "• The database 'pina_antique_db' exists (run database_setup.sql)\n" +
                    "• Credentials in DAL/DatabaseConnection.cs are correct",
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}