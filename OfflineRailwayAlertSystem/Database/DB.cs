using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OfflineRailwayAlertSystem.Database
{
    internal class DB
    {

        private static readonly string connectionString =
            "Server=127.0.0.1;" +
            "Database=railway_db;" +
            "Uid=root;" +
            "Pwd=" + Environment.GetEnvironmentVariable("RAILWAY_DB_PASSWORD") + ";" +
            "Port=3306;";


        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (MySqlConnection con = GetConnection())
                {
                    con.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database connection failed: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }
        }
    }
}
