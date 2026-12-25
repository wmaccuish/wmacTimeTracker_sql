using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace wmacTimeTracker
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                using (var dal = new DataAccessLayer())
                {
                    if (!dal.DatabaseExists() || !dal.DatabaseIsAvailable())
                    {
                        Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Database unavailable");
                        MessageBox.Show("The configured database is unavailable. Confirm the SQL Server instance in App.config and run Requirements\\wmacTimeTracker_create_tables.sql in SSMS.",
                            "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new Form1());
            }
            catch (Exception ex)
            {
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Application startup failed: {ex.Message}");
                MessageBox.Show("Application startup failed: " + ex.Message,
                    "wmacTimeTracker", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Messages.Add($@"Info|{Environment.MachineName}|{Environment.UserName}|Form closing");
            Application.Exit();
        }
    }
}
