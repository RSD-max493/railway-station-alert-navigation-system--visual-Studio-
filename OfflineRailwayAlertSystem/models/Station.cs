using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OfflineRailwayAlertSystem.models
{
    internal class Station
    {

        public int StationId { get; set; }
        public string StationName { get; set; } = "";
        public string StationCode { get; set; } = "";
        public int StationOrder { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public override string ToString()
        {
            return StationName;
        }
    }
}
