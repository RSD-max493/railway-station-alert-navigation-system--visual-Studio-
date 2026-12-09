using MySql.Data.MySqlClient;
using OfflineRailwayAlertSystem.Database;
using OfflineRailwayAlertSystem.models;
using OfflineRailwayAlertSystem.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace OfflineRailwayAlertSystem.forms
{
    public partial class NavigationForm : Form
    {
        private AccelerometerStepReceiver accelerometer;

        private int stepsSinceLastStation = 0;
        private const int STEPS_PER_STATION = 5;

        // Journey information
        private readonly int startStationId;
        private readonly int destinationStationId;

        private List<Station> journeyStations =
            new List<Station>();

        private int currentIndex = 0;


        public NavigationForm(int startId, int destinationId)
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;

            startStationId = startId;
            destinationStationId = destinationId;

            lblGPSStatus.Text = "SENSOR: LOADING JOURNEY...";
            lblGPSStatus.ForeColor = Color.DarkOrange;

            LoadJourneyStations();

            if (journeyStations.Count > 0)
            {
                StartAccelerometer();
            }
            else
            {
                lblGPSStatus.Text = "SENSOR: JOURNEY NOT LOADED";
                lblGPSStatus.ForeColor = Color.Red;
            }
        }
        private void StartAccelerometer()
        {
            if (accelerometer != null)
                return;

            accelerometer = new AccelerometerStepReceiver();

            accelerometer.PhoneConnected += () =>
            {
                UpdateUI(() =>
                {
                    lblGPSStatus.Text = "SENSOR: CONNECTED - HYPERIMU";
                    lblGPSStatus.ForeColor = Color.Green;
                });
            };

            accelerometer.PhoneDisconnected += () =>
            {
                UpdateUI(() =>
                {
                    if (!IsDisposed &&
                        currentIndex < journeyStations.Count - 1)
                    {
                        lblGPSStatus.Text = "SENSOR: DISCONNECTED";
                        lblGPSStatus.ForeColor = Color.Red;
                    }
                });
            };

            accelerometer.RawDataReceived += data =>
            {
                UpdateUI(() =>
                {
                    lblAlert.Text = "Sensor data: " + data;
                });
            };

            accelerometer.StepDetected += () =>
            {
                UpdateUI(() =>
                {
                    if (journeyStations.Count == 0)
                        return;

                    if (currentIndex >= journeyStations.Count - 1)
                        return;

                    stepsSinceLastStation++;

                    lblAlert.Text =
                        "Movement detected: " +
                        stepsSinceLastStation + "/" +
                        STEPS_PER_STATION;

                    if (stepsSinceLastStation >= STEPS_PER_STATION)
                    {
                        stepsSinceLastStation = 0;

                        MoveToNextStation();
                    }
                });
            };

            accelerometer.ReceiverError += error =>
            {
                UpdateUI(() =>
                {
                    lblGPSStatus.Text = "SENSOR ERROR: " + error;
                    lblGPSStatus.ForeColor = Color.Red;
                });
            };

            accelerometer.Start();

            lblGPSStatus.Text =
                "SENSOR: LISTENING ON PORT 2068";

            lblGPSStatus.ForeColor = Color.DarkOrange;
        }

        // ==========================================
        // UPDATE WINDOWS FORMS UI SAFELY
        // ==========================================

        private void UpdateUI(Action action)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(action);
                }
                catch (InvalidOperationException)
                {
                    // Form is closing.
                }
            }
            else
            {
                action();
            }
        }

        // ==========================================
        // LOAD JOURNEY STATIONS FROM MYSQL
        // ==========================================

        private void LoadJourneyStations()
        {
            try
            {
                journeyStations.Clear();

                using (MySqlConnection con = DB.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT
                            s.station_id,
                            s.station_name,
                            s.station_code,
                            s.latitude,
                            s.longitude

                        FROM route_stations rs

                        INNER JOIN stations s
                            ON rs.station_id = s.station_id

                        WHERE rs.route_id = (

                            SELECT rs1.route_id

                            FROM route_stations rs1

                            INNER JOIN route_stations rs2
                                ON rs1.route_id = rs2.route_id

                            WHERE rs1.station_id = @start
                              AND rs2.station_id = @destination
                              AND rs1.station_order < rs2.station_order

                            LIMIT 1
                        )

                        AND rs.station_order >= (

                            SELECT station_order
                            FROM route_stations
                            WHERE station_id = @start
                            LIMIT 1
                        )

                        AND rs.station_order <= (

                            SELECT station_order
                            FROM route_stations
                            WHERE station_id = @destination
                            LIMIT 1
                        )

                        ORDER BY rs.station_order";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@start", startStationId);

                        cmd.Parameters.AddWithValue(
                            "@destination", destinationStationId);

                        using (MySqlDataReader reader =
                            cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                journeyStations.Add(new Station
                                {
                                    StationId = Convert.ToInt32(
                                        reader["station_id"]),

                                    StationName =
                                        reader["station_name"].ToString(),

                                    StationCode =
                                        reader["station_code"].ToString(),

                                    Latitude = Convert.ToDouble(
                                        reader["latitude"]),

                                    Longitude = Convert.ToDouble(
                                        reader["longitude"])
                                });
                            }
                        }
                    }
                }

                if (journeyStations.Count < 2 ||
                    journeyStations[0].StationId != startStationId ||
                    journeyStations[journeyStations.Count - 1].StationId
                        != destinationStationId)
                {
                    MessageBox.Show(
                        "Could not load a valid journey route.");

                    journeyStations.Clear();
                    Close();
                    return;
                }

                currentIndex = 0;

                stepsSinceLastStation = 0;

                DisplayNavigation();

                lblGPSStatus.Text = "SENSOR: NOT CONNECTED";
                lblGPSStatus.ForeColor = Color.DarkOrange;

                lblAlert.Text =
                    "Journey started. Waiting for phone movement.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Navigation loading error: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // DISPLAY NAVIGATION INFORMATION
        // ==========================================

        private void DisplayNavigation()
        {
            if (journeyStations.Count == 0)
                return;

            Station current = journeyStations[currentIndex];

            lblStartStation.Text =
                "Starting Station: " +
                journeyStations[0].StationName;

            lblDestination.Text =
                "Destination: " +
                journeyStations[journeyStations.Count - 1]
                    .StationName;

            lblCurrent.Text =
                "Current Station: " +
                current.StationName;

            lblPrevious.Text = currentIndex > 0
                ? "Previous Station: " +
                  journeyStations[currentIndex - 1].StationName
                : "Previous Station: None";

            lblNext.Text =
                currentIndex < journeyStations.Count - 1
                ? "Next Station: " +
                  journeyStations[currentIndex + 1].StationName
                : "Next Station: None";

            int progress = (int)Math.Round(
                (double)currentIndex /
                (journeyStations.Count - 1) * 100);

            progressJourney.Value =
                Math.Max(0, Math.Min(100, progress));

            lblProgress.Text =
                "Journey Progress: " + progress + "%";
        }

        // ==========================================
        // MOVE TO NEXT STATION
        // ==========================================

        private void MoveToNextStation()
        {
            if (journeyStations.Count == 0)
                return;

            if (currentIndex >= journeyStations.Count - 1)
                return;

            currentIndex++;

            stepsSinceLastStation = 0;

            DisplayNavigation();

            // Warning: one station before destination
            if (currentIndex == journeyStations.Count - 2)
            {
                string destination =
                    journeyStations[journeyStations.Count - 1]
                        .StationName;

                lblAlert.Text =
                    "WARNING! NEXT STATION: " + destination;

                lblAlert.ForeColor = Color.DarkOrange;

                MessageBox.Show(
                    "Attention! Your destination is the next station: " +
                    destination,
                    "Destination Alert",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            // Final destination reached
            if (currentIndex == journeyStations.Count - 1)
            {
                string destination =
                    journeyStations[journeyStations.Count - 1]
                        .StationName;

                lblAlert.Text =
                    "ARRIVED AT YOUR DESTINATION: " + destination;

                lblAlert.ForeColor = Color.Green;

                MessageBox.Show(
                    "You have arrived at your final destination: " +
                    destination + "!",
                    "Arrival Notification",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                StopUdpListener();
            }
        }

        // ==========================================
        // STOP SENSOR RECEIVER
        // ==========================================

        private void StopUdpListener()
        {
            if (accelerometer != null)
            {
                AccelerometerStepReceiver oldReceiver =
                    accelerometer;

                accelerometer = null;

                oldReceiver.Stop();
            }
        }









        // ==========================================
        // FORM CLOSING
        // ==========================================

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            StopUdpListener();

            base.OnFormClosed(e);
        }

        private void NavigationForm_FormClosing(
            object sender, FormClosingEventArgs e)
        {
            StopUdpListener();
        }




        // ==========================================
        // SHOW AI ASSISTANT WINDOW
        // ==========================================

        private void ShowAIAssistant()
        {
            using (AIAssistantForm aiForm =
        new AIAssistantForm())
            {
                aiForm.ShowDialog(this);
            }
        }

        // ==========================================
        // OFFLINE RULE-BASED AI RESPONSE
        // ==========================================



        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnStopJourney_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
               "Are you sure you want to stop this journey?",
               "Stop Journey",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question
           );

            if (result == DialogResult.Yes)
            {
                StopUdpListener();
                Close();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            StopUdpListener();
            Close();
        }


        private void btnAIAssistant_Click(object sender, EventArgs e)
        {
            ShowAIAssistant();
        }






        private void NavigationForm_Load(object sender, EventArgs e)
        {

        }

        private void lblDestination_Click(object sender, EventArgs e)
        {

        }

        private void lblNext_Click(object sender, EventArgs e)
        {

        }

        private void lblPrevious_Click(object sender, EventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblCurrent_Click(object sender, EventArgs e)
        {

        }
    }
}
