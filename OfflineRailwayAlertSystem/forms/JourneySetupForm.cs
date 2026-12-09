using MySql.Data.MySqlClient;
using OfflineRailwayAlertSystem.Database;
using OfflineRailwayAlertSystem.models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OfflineRailwayAlertSystem.forms;
namespace OfflineRailwayAlertSystem.forms
{
    public partial class JourneySetupForm : Form
    {
        public JourneySetupForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            LoadStations();

            cmbStartStation.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDestination.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        private void LoadStations()
        {
            try
            {
                List<Station> stations = new List<Station>();

                using (MySqlConnection con = DB.GetConnection())
                {
                    con.Open();

                    string query = @"SELECT station_id, station_name,
                                            station_code, latitude, longitude
                                     FROM stations
                                     ORDER BY station_name";

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            stations.Add(new Station
                            {
                                StationId = Convert.ToInt32(reader["station_id"]),
                                StationName = reader["station_name"].ToString(),
                                StationCode = reader["station_code"].ToString(),
                                Latitude = Convert.ToDouble(reader["latitude"]),
                                Longitude = Convert.ToDouble(reader["longitude"])
                            });
                        }
                    }
                }

                // Bind starting station
                cmbStartStation.DataSource = new List<Station>(stations);
                cmbStartStation.DisplayMember = "StationName";
                cmbStartStation.ValueMember = "StationId";
                cmbStartStation.SelectedIndex = -1;

                // Bind destination station
                cmbDestination.DataSource = new List<Station>(stations);
                cmbDestination.DisplayMember = "StationName";
                cmbDestination.ValueMember = "StationId";
                cmbDestination.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Station loading error: " + ex.Message);
            }
        }
        private bool ValidateJourney(int startId, int destinationId)
        {
            using (MySqlConnection con = DB.GetConnection())
            {
                con.Open();

                string query = @"
                    SELECT COUNT(*)
                    FROM route_stations rs1
                    INNER JOIN route_stations rs2
                        ON rs1.route_id = rs2.route_id
                    WHERE rs1.station_id = @start
                      AND rs2.station_id = @destination
                      AND rs1.station_order < rs2.station_order";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@start", startId);
                    cmd.Parameters.AddWithValue("@destination", destinationId);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    return count > 0;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cmbStartStation.SelectedIndex = -1;
            cmbDestination.SelectedIndex = -1;
        }

        private void btnStartJourney_Click(object sender, EventArgs e)
        {

            if (cmbStartStation.SelectedIndex == -1 ||
                cmbDestination.SelectedIndex == -1)
            {
                MessageBox.Show("Please select starting and destination stations.");
                return;
            }

            int startId = Convert.ToInt32(cmbStartStation.SelectedValue);
            int destinationId = Convert.ToInt32(cmbDestination.SelectedValue);

            NavigationForm navigation =
                new NavigationForm(startId, destinationId);

            this.Hide();
            navigation.ShowDialog();
            this.Show();

            if (startId == destinationId)
            {
                MessageBox.Show("Starting station and destination cannot be the same.");
                return;
            }

            try
            {
                if (!ValidateJourney(startId, destinationId))
                {
                    MessageBox.Show(
                        "Invalid journey!\nThe selected stations must be in the same route, " +
                        "and the destination must come after the starting station."
                    );
                    return;
                }

                string startName = cmbStartStation.Text;
                string destinationName = cmbDestination.Text;

                MessageBox.Show(
                    "Journey details confirmed!\n\n" +
                    "Starting Station: " + startName + "\n" +
                    "Destination: " + destinationName,
                    "Journey Ready",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Next step: open JourneyTrackingForm
            }
            catch (Exception ex)
            {
                MessageBox.Show("Journey error: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void JourneySetupForm_Load(object sender, EventArgs e)
        {

        }

        private void cmbStartStation_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
