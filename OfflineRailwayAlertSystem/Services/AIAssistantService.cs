using OfflineRailwayAlertSystem.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OfflineRailwayAlertSystem.Services
{
    internal class AIAssistantService
    {
        public string GetResponse(
            string question,
            List<Station> journeyStations,
            int currentIndex)
        {
            if (string.IsNullOrWhiteSpace(question))
                return "Please enter your question.";

            question = question.ToLowerInvariant();

            if (journeyStations == null ||
                journeyStations.Count == 0)
            {
                return "No journey information is available.";
            }

            if (currentIndex < 0 ||
                currentIndex >= journeyStations.Count)
            {
                return "Journey information is invalid.";
            }

            Station current = journeyStations[currentIndex];

            Station destination =
                journeyStations[journeyStations.Count - 1];

            int remaining =
                journeyStations.Count - 1 - currentIndex;

            // Greeting
            if (question.Contains("hello") ||
                question == "hi" ||
                question.Contains("hey"))
            {
                return "Hello! Welcome to Railway AI Assistant. " +
                       "How can I help you?";
            }

            // Current station
            if (question.Contains("current station") ||
                question.Contains("where am i"))
            {
                return "Your current station is " +
                       current.StationName + ".";
            }

            // Next station
            if (question.Contains("next station") ||
                question.Contains("upcoming station"))
            {
                if (remaining == 0)
                    return "You have already reached your destination.";

                return "Your next station is " +
                    journeyStations[currentIndex + 1].StationName + ".";
            }

            // Previous station
            if (question.Contains("previous station") ||
                question.Contains("last station"))
            {
                if (currentIndex == 0)
                    return "You are at your starting station.";

                return "Your previous station is " +
                    journeyStations[currentIndex - 1].StationName + ".";
            }

            // Destination
            if (question.Contains("destination") ||
                question.Contains("where am i going"))
            {
                return "Your destination is " +
                    destination.StationName + ".";
            }

            // Remaining stations
            if (question.Contains("remaining") ||
                question.Contains("how many stations"))
            {
                return "You have " + remaining +
                    " station(s) remaining before reaching " +
                    destination.StationName + ".";
            }

            // Warning
            if (question.Contains("warning") ||
                question.Contains("get ready") ||
                question.Contains("when should"))
            {
                if (remaining == 0)
                    return "You have already arrived at your destination.";

                if (remaining == 1)
                    return "Get ready! Your destination is the next station: " +
                           destination.StationName + ".";

                return "Your destination is " +
                    destination.StationName +
                    ". Get ready at the station before your destination.";
            }

            // Journey progress
            if (question.Contains("progress"))
            {
                int progress = (int)Math.Round(
                    (double)currentIndex /
                    (journeyStations.Count - 1) * 100);

                return "Your journey progress is " +
                    progress + "%.";
            }

            // Starting station
            if (question.Contains("starting station") ||
                question.Contains("start station"))
            {
                return "Your starting station is " +
                    journeyStations[0].StationName + ".";
            }

            // Full route
            if (question.Contains("full route") ||
                question.Contains("all stations"))
            {
                string route = "Your journey route:\n";

                for (int i = 0; i < journeyStations.Count; i++)
                {
                    route += (i + 1) + ". " +
                        journeyStations[i].StationName + "\n";
                }

                return route;
            }

            return "Sorry, I cannot answer that question yet.\n\n" +
                   "Try asking:\n" +
                   "- What is my current station?\n" +
                   "- What is my next station?\n" +
                   "- What is my destination?\n" +
                   "- How many stations remaining?\n" +
                   "- What is my journey progress?\n" +
                   "- Show my full route.";
        }
    }
}
