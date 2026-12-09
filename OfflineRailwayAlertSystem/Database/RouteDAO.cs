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
    internal class RouteDAO
    {

        public Route GetRouteById(int routeId)
        {
            string routeQuery = @"
                SELECT route_id, route_name
                FROM routes
                WHERE route_id = @id";

            string stationQuery = @"
                SELECT s.station_id,
                       s.station_name,
                       s.station_code,
                       s.latitude,
                       s.longitude,
                       rs.station_order
                FROM route_stations rs
                INNER JOIN stations s
                    ON s.station_id = rs.station_id
                WHERE rs.route_id = @id
                ORDER BY rs.station_order";

            using (MySqlConnection con = DB.GetConnection())
            {
                con.Open();

                Route route;

                using (MySqlCommand cmd =
                       new MySqlCommand(routeQuery, con))
                {
                    cmd.Parameters.AddWithValue("@id", routeId);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        route = new Route(
                            reader.GetInt32("route_id"),
                            reader.GetString("route_name"));
                    }
                }

                using (MySqlCommand cmd =
                       new MySqlCommand(stationQuery, con))
                {
                    cmd.Parameters.AddWithValue("@id", routeId);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            route.AddStation(new Station
                            {
                                StationId = reader.GetInt32("station_id"),
                                StationName = reader.GetString("station_name"),
                                StationCode = reader.GetString("station_code"),
                                Latitude = reader.GetDouble("latitude"),
                                Longitude = reader.GetDouble("longitude"),
                                StationOrder = reader.GetInt32("station_order")
                            });
                        }
                    }
                }

                return route;
            }
        }
    }
}
