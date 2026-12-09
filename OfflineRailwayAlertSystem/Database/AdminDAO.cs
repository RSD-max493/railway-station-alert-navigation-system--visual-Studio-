using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OfflineRailwayAlertSystem.Database;

namespace OfflineRailwayAlertSystem.Database
{
    internal class AdminDAO
    {
        public bool Login(string username, string password)
        {
            try
            {
                using (MySqlConnection con = DB.GetConnection())
                {
                    con.Open();

                    string query = @"SELECT COUNT(*)
                                     FROM admin_users
                                     WHERE username = @username
                                     AND password = @password";

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        int result = Convert.ToInt32(cmd.ExecuteScalar());

                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message);
                return false;
            }
        }
    }
}
