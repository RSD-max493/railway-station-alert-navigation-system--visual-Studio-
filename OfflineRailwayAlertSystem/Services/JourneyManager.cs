using OfflineRailwayAlertSystem.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OfflineRailwayAlertSystem.Services
{
    internal class JourneyManager
    {

        private readonly Route route;
        private readonly int startingStationIndex;
        private readonly int destinationIndex;

        private int currentStationIndex;
        private readonly int direction;

        private bool destinationAlertShown;
        private bool arrivalAlertShown;

        public JourneyManager(
            Route route,
            int startingStationIndex,
            int destinationIndex)
        {
            if (route == null || route.Stations == null ||
                route.Stations.Count == 0)
                throw new ArgumentException("Route has no stations.");

            if (startingStationIndex < 0 ||
                startingStationIndex >= route.Stations.Count)
                throw new ArgumentException("Invalid starting station.");

            if (destinationIndex < 0 ||
                destinationIndex >= route.Stations.Count)
                throw new ArgumentException("Invalid destination station.");

            if (startingStationIndex == destinationIndex)
                throw new ArgumentException(
                    "Start and destination cannot be the same.");

            this.route = route;
            this.startingStationIndex = startingStationIndex;
            this.currentStationIndex = startingStationIndex;
            this.destinationIndex = destinationIndex;

            direction = destinationIndex > startingStationIndex ? 1 : -1;
        }

        public Station CurrentStation =>
            route.Stations[currentStationIndex];

        public Station PreviousStation
        {
            get
            {
                if (currentStationIndex == startingStationIndex)
                    return null;

                return route.Stations[currentStationIndex - direction];
            }
        }

        public Station NextStation
        {
            get
            {
                if (HasReachedDestination)
                    return null;

                return route.Stations[currentStationIndex + direction];
            }
        }

        public Station Destination =>
            route.Stations[destinationIndex];

        public bool HasReachedDestination =>
            currentStationIndex == destinationIndex;

        public int CurrentStationIndex => currentStationIndex;

        public int GetProgressPercentage()
        {
            int totalStations = Math.Abs(
                destinationIndex - startingStationIndex);

            int travelledStations = Math.Abs(
                currentStationIndex - startingStationIndex);

            if (totalStations == 0)
                return 100;

            return (int)Math.Round(
                (double)travelledStations / totalStations * 100);
        }

        public bool MoveToNextStation()
        {
            if (HasReachedDestination)
                return false;

            int newIndex = currentStationIndex + direction;

            if (newIndex < 0 || newIndex >= route.Stations.Count)
                return false;

            if (direction == 1 && newIndex > destinationIndex)
                return false;

            if (direction == -1 && newIndex < destinationIndex)
                return false;

            currentStationIndex = newIndex;
            return true;
        }

        public bool IsDestinationNext()
        {
            return !HasReachedDestination &&
                   currentStationIndex + direction == destinationIndex;
        }

        public bool ShouldShowDestinationAlert()
        {
            if (!destinationAlertShown && IsDestinationNext())
            {
                destinationAlertShown = true;
                return true;
            }

            return false;
        }

        public bool ShouldShowArrivalAlert()
        {
            if (!arrivalAlertShown && HasReachedDestination)
            {
                arrivalAlertShown = true;
                return true;
            }

            return false;
        }
        }
    }
