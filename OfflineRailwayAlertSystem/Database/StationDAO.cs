using MySql.Data.MySqlClient;
using OfflineRailwayAlertSystem.models;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OfflineRailwayAlertSystem.Database
{
    internal class StationDAO
    {
        public List<Station> GetAllStations()
        {
            List<Station> stations = new List<Station>();

            try
            {
                using (MySqlConnection con = DB.GetConnection())
                {
                    con.Open();

                    string query = @"SELECT station_id,
                                            station_name,
                                            station_code,
                                            latitude,
                                            longitude
                                     FROM stations
                                     ORDER BY station_id";

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Station station = new Station
                            {
                                StationId = Convert.ToInt32(reader["station_id"]),
                                StationName = reader["station_name"].ToString() ?? "",
                                StationCode = reader["station_code"].ToString() ?? "",
                                Latitude = Convert.ToDouble(reader["latitude"]),
                                Longitude = Convert.ToDouble(reader["longitude"])
                            };

                            stations.Add(station);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Station loading error: " + ex.Message);
            }

            return stations;
        }
        public void AddStation(Station station)
        {
            using (MySqlConnection con = DB.GetConnection())
            {
                con.Open();

                string query = @"INSERT INTO stations
            (station_name, station_code, latitude, longitude)
            VALUES (@name, @code, @latitude, @longitude)";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@name", station.StationName);
                    cmd.Parameters.AddWithValue("@code", station.StationCode);
                    cmd.Parameters.AddWithValue("@latitude", station.Latitude);
                    cmd.Parameters.AddWithValue("@longitude", station.Longitude);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateStation(Station station)
        {
            using (MySqlConnection con = DB.GetConnection())
            {
                con.Open();

                string query = @"UPDATE stations SET
            station_name=@name,
            station_code=@code,
            latitude=@latitude,
            longitude=@longitude
            WHERE station_id=@id";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", station.StationId);
                    cmd.Parameters.AddWithValue("@name", station.StationName);
                    cmd.Parameters.AddWithValue("@code", station.StationCode);
                    cmd.Parameters.AddWithValue("@latitude", station.Latitude);
                    cmd.Parameters.AddWithValue("@longitude", station.Longitude);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteStation(int stationId)
        {
            using (MySqlConnection con = DB.GetConnection())
            {
                con.Open();

                string query = "DELETE FROM stations WHERE station_id=@id";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", stationId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
