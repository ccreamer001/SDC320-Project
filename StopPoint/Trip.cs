using System.Collections.Generic;
using System.Linq;

namespace StopPoint
{
    /// <summary>
    /// Demonstrates composition by encapsulating an assigned Vehicle and a collection of Waypoints.
    /// </summary>
    public class Trip
    {
        public int TripId { get; set; }
        public string TripName { get; set; }
        public Vehicle AssignedVehicle { get; set; }
        public List<Waypoint> Waypoints { get; private set; }

        public Trip(int tripId, string tripName, Vehicle assignedVehicle)
        {
            TripId = tripId;
            TripName = tripName;
            AssignedVehicle = assignedVehicle;
            Waypoints = new List<Waypoint>();
        }

        public void AddWaypoint(Waypoint waypoint)
        {
            waypoint.TripId = TripId;
            Waypoints.Add(waypoint);
        }

        public bool RemoveWaypoint(int waypointId)
        {
            var target = Waypoints.FirstOrDefault(w => w.WaypointId == waypointId);
            if (target == null) return false;
            return Waypoints.Remove(target);
        }

        public double GetTotalDistance()
        {
            return Waypoints.Sum(w => w.DistanceFromPrevMiles);
        }

        public double GetTotalFuelEstimate()
        {
            return AssignedVehicle.CalculateFuelNeeded(GetTotalDistance());
        }

        /// <summary>
        /// Checks all route segments against the assigned vehicle's height clearance.
        /// </summary>
        public List<string> CheckRouteClearances()
        {
            var alerts = new List<string>();
            foreach (var wp in Waypoints)
            {
                if (!AssignedVehicle.ValidateClearance(wp.MaxClearanceFeet))
                {
                    alerts.Add($"WARNING at '{wp.LocationName}': Vehicle height ({AssignedVehicle.HeightFeet:F1} ft) exceeds clearance ({wp.MaxClearanceFeet:F1} ft).");
                }
            }
            return alerts;
        }

        public override string ToString()
        {
            return $"Trip #{TripId}: {TripName} | Vehicle: {AssignedVehicle.Name} | Stops: {Waypoints.Count} | Total: {GetTotalDistance():F1} mi (~{GetTotalFuelEstimate():F1} gal)";
        }
    }
}