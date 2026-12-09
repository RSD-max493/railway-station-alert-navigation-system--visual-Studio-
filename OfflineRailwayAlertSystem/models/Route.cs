using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OfflineRailwayAlertSystem.models
{
    internal class Route
    {
        public int RouteId { get; set; }
        public string RouteName { get; set; }

        public List<Station> Stations { get; private set; }

        public Route(int routeId, string routeName)
        {
            RouteId = routeId;
            RouteName = routeName;
            Stations = new List<Station>();
        }

        public void AddStation(Station station)
        {
            if (station != null)
                Stations.Add(station);
        }

        public Station GetStation(int index)
        {
            if (index >= 0 && index < Stations.Count)
                return Stations[index];

            return null;
        }

        public int FindStationIndex(int stationId)
        {
            return Stations.FindIndex(
                s => s.StationId == stationId);
        }
    }
}
