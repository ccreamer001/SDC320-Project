namespace StopPoint
{
    /// <summary>
    /// Represents a single ordered stop along a trip itinerary.
    /// </summary>
    public class Waypoint
    {
        public int WaypointId { get; set; }
        public int TripId { get; set; }
        public string LocationName { get; set; }
        public string StopType { get; set; }
        public double DistanceFromPrevMiles { get; set; }
        public double MaxClearanceFeet { get; set; }

        public Waypoint(
            int waypointId,
            int tripId,
            string locationName,
            string stopType,
            double distanceFromPrevMiles,
            double maxClearanceFeet)
        {
            WaypointId = waypointId;
            TripId = tripId;
            LocationName = locationName;
            StopType = stopType;
            DistanceFromPrevMiles = distanceFromPrevMiles;
            MaxClearanceFeet = maxClearanceFeet;
        }

        public override string ToString()
        {
            return $"Stop #{WaypointId}: {LocationName} [{StopType}] | +{DistanceFromPrevMiles:F1} mi | Min Clearance: {MaxClearanceFeet:F1} ft";
        }
    }
}