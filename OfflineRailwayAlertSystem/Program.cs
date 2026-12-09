using OfflineRailwayAlertSystem.Database;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OfflineRailwayAlertSystem
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

                Application.EnableVisualStyles();

                Application.SetCompatibleTextRenderingDefault(false);

                // Test database connection
                if (DB.TestConnection())
                {
                    MessageBox.Show("Database Connected Successfully!");

                    Application.Run(new WelcomeForm());

            }
        }
    }
}
