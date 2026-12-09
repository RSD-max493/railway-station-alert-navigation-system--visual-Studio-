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

namespace OfflineRailwayAlertSystem.forms
{
    public partial class AdminDashboardForm : Form
    {
        private StationDAO stationDAO = new StationDAO();

        private int selectedStationId = 0;
        public AdminDashboardForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;

            txtStationID.ReadOnly = false;

            dgvStations.ReadOnly = true;
            dgvStations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStations.MultiSelect = false;
            dgvStations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStations.AllowUserToAddRows = false;

            LoadStations();
        }

        private void LoadStations()
        {
            try
            {
                dgvStations.DataSource = null;
                dgvStations.DataSource = stationDAO.GetAllStations();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loading error: " + ex.Message);
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0)
                return;

            Station station =
                dgvStations.Rows[e.RowIndex].DataBoundItem as Station;

            if (station == null)
                return;

            selectedStationId = station.StationId;

            txtStationID.Text = station.StationId.ToString();
            txtStationName.Text = station.StationName;
            txtStationCode.Text = station.StationCode;
            txtLatitude.Text = station.Latitude.ToString();
            txtLongitude.Text = station.Longitude.ToString();


            txtStationID.ReadOnly = true;
        }


        private void button3_Click(object sender, EventArgs e)
        {

            if (selectedStationId == 0)
            {
                MessageBox.Show("Please select a station from the table first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this station?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    stationDAO.DeleteStation(selectedStationId);

                    MessageBox.Show("Station deleted successfully!");

                    LoadStations();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Delete error: " + ex.Message +
                        "\nThis station may be linked to a route."
                    );
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadStations();
            ClearFields();

            MessageBox.Show("Station details refreshed.");
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            Station station = new Station
            {
                StationId = Convert.ToInt32(txtStationID.Text),
                StationName = txtStationName.Text.Trim(),
                StationCode = txtStationCode.Text.Trim(),
                Latitude = Convert.ToDouble(txtLatitude.Text),
                Longitude = Convert.ToDouble(txtLongitude.Text)
            };

            try
            {
                if (selectedStationId == 0)
                {
                    stationDAO.AddStation(station);
                    MessageBox.Show("Station added successfully!");
                }
                else
                {
                    station.StationId = selectedStationId;
                    stationDAO.UpdateStation(station);
                    MessageBox.Show("Station updated successfully!");
                }

                LoadStations();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save error: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            txtStationID.Clear();
            txtStationName.Clear();
            txtStationCode.Clear();
            txtLatitude.Clear();
            txtLongitude.Clear();

            selectedStationId = 0;

            txtStationID.ReadOnly = false;

            dgvStations.ClearSelection();
            txtStationID.Focus();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void dgvStations_CellClick(
           object sender,
           DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Station station =
                dgvStations.Rows[e.RowIndex].DataBoundItem as Station;

            if (station == null)
                return;

            selectedStationId = station.StationId;

            txtStationID.Text = station.StationId.ToString();
            txtStationName.Text = station.StationName;
            txtStationCode.Text = station.StationCode;
            txtLatitude.Text = station.Latitude.ToString();
            txtLongitude.Text = station.Longitude.ToString();
        }
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtStationID.Text) ||
                string.IsNullOrWhiteSpace(txtStationName.Text) ||
                string.IsNullOrWhiteSpace(txtStationCode.Text) ||
                string.IsNullOrWhiteSpace(txtLatitude.Text) ||
                string.IsNullOrWhiteSpace(txtLongitude.Text))
            {
                MessageBox.Show("Please fill all fields.");
                return false;
            }

            if (!int.TryParse(txtStationID.Text, out int stationId) ||
                stationId <= 0)
            {
                MessageBox.Show("Station ID must be a positive whole number.");
                return false;
            }

            if (!double.TryParse(txtLatitude.Text, out double latitude) ||
                !double.TryParse(txtLongitude.Text, out double longitude))
            {
                MessageBox.Show("Latitude and longitude must be numbers.");
                return false;
            }

            if (latitude < -90 || latitude > 90 ||
                longitude < -180 || longitude > 180)
            {
                MessageBox.Show("Invalid latitude or longitude.");
                return false;
            }

            return true;
        }


        private void txtStationID_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtStationName_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
