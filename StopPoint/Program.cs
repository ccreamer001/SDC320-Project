using System;
using System.Collections.Generic;

namespace StopPoint
{
    /// <summary>
    /// Console UI entry point demonstrating OOP classes, polymorphism, composition, and interactive menu flow.
    /// (SQLite persistence will be integrated in Week 4).
    /// </summary>
    internal class Program
    {
        private static readonly List<Vehicle> _vehicles = new List<Vehicle>();
        private static readonly List<Trip> _trips = new List<Trip>();
        private static int _nextTripId = 1;
        private static int _nextWaypointId = 1;

        private static void Main(string[] args)
        {
            SeedSampleData();

            bool running = true;
            while (running)
            {
                DisplayMainMenu();
                string choice = Console.ReadLine()?.Trim() ?? string.Empty;

                switch (choice)
                {
                    case "1":
                        HandleViewVehicles();
                        break;
                    case "2":
                        HandleViewTrips();
                        break;
                    case "3":
                        HandleCreateTrip();
                        break;
                    case "4":
                        HandleAddWaypoint();
                        break;
                    case "5":
                        HandleUpdateWaypoint();
                        break;
                    case "6":
                        HandleDeleteTrip();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("Exiting StopPoint. Safe travels!");
                        break;
                    default:
                        Console.WriteLine("Invalid selection. Please enter a valid menu option.");
                        break;
                }
            }
        }

        private static void SeedSampleData()
        {
            // Polymorphic collection of Vehicle subclasses
            var towRig = new TowRig(1, "Dodge Ram 1500 + 26ft Travel Trailer", 11.2, 26.0, 11.5, 11500, 26.0);
            var motorhome = new Motorhome(2, "Winnebago Vista 31B", 12.4, 80.0, 8.2, "Class A", true);

            _vehicles.Add(towRig);
            _vehicles.Add(motorhome);

            var sampleTrip = new Trip(_nextTripId++, "Outer Banks Coastal Run", towRig);
            sampleTrip.AddWaypoint(new Waypoint(_nextWaypointId++, sampleTrip.TripId, "Spartanburg, SC (Departure)", "RestArea", 0.0, 14.5));
            sampleTrip.AddWaypoint(new Waypoint(_nextWaypointId++, sampleTrip.TripId, "Raleigh Travel Center", "Fuel", 215.0, 14.0));
            sampleTrip.AddWaypoint(new Waypoint(_nextWaypointId++, sampleTrip.TripId, "Bodie Island Lighthouse Overlook", "Overlook", 185.5, 11.0)); // Triggers clearance alert!
            sampleTrip.AddWaypoint(new Waypoint(_nextWaypointId++, sampleTrip.TripId, "Southern Shores Campground", "Campsite", 18.0, 13.5));

            _trips.Add(sampleTrip);
        }

        private static void DisplayMainMenu()
        {
            Console.WriteLine("\n==========================================");
            Console.WriteLine("       STOPPOINT RV TRIP PLANNER          ");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. View Saved Vehicles (Polymorphism Demo)");
            Console.WriteLine("2. View All Trips & Clearance Checks");
            Console.WriteLine("3. Create New Trip");
            Console.WriteLine("4. Add Waypoint to Existing Trip");
            Console.WriteLine("5. Update Waypoint Clearance/Distance");
            Console.WriteLine("6. Delete Trip");
            Console.WriteLine("0. Exit");
            Console.Write("Select an option: ");
        }

        private static void HandleViewVehicles()
        {
            Console.WriteLine("\n--- Saved Vehicles ---");
            foreach (Vehicle v in _vehicles)
            {
                // Demonstrates polymorphism via overridden ToString() and GetSummary()
                Console.WriteLine(v.ToString());
            }
        }

        private static void HandleViewTrips()
        {
            Console.WriteLine("\n--- Planned Trips ---");
            if (_trips.Count == 0)
            {
                Console.WriteLine("No trips found.");
                return;
            }

            foreach (Trip trip in _trips)
            {
                Console.WriteLine($"\n{trip}");
                foreach (Waypoint wp in trip.Waypoints)
                {
                    Console.WriteLine($"   -> {wp}");
                }

                var alerts = trip.CheckRouteClearances();
                if (alerts.Count > 0)
                {
                    foreach (string alert in alerts)
                    {
                        Console.WriteLine($"   [!] {alert}");
                    }
                }
                else
                {
                    Console.WriteLine("   [OK] All route clearances verified safe.");
                }
            }
        }

        private static void HandleCreateTrip()
        {
            Console.Write("\nEnter new trip name: ");
            string name = Console.ReadLine()?.Trim() ?? "Untitled Trip";

            HandleViewVehicles();
            Console.Write("Enter Vehicle ID to assign: ");
            if (!int.TryParse(Console.ReadLine(), out int vId))
            {
                Console.WriteLine("Invalid Vehicle ID.");
                return;
            }

            Vehicle? selected = _vehicles.Find(v => v.VehicleId == vId);
            if (selected == null)
            {
                Console.WriteLine("Vehicle not found.");
                return;
            }

            var newTrip = new Trip(_nextTripId++, name, selected);
            _trips.Add(newTrip);
            Console.WriteLine($"Created: {newTrip}");
        }

        private static void HandleAddWaypoint()
        {
            HandleViewTrips();
            Console.Write("\nEnter Trip ID to add a waypoint to: ");
            if (!int.TryParse(Console.ReadLine(), out int tId)) return;

            Trip? trip = _trips.Find(t => t.TripId == tId);
            if (trip == null)
            {
                Console.WriteLine("Trip not found.");
                return;
            }

            Console.Write("Location Name: ");
            string loc = Console.ReadLine()?.Trim() ?? "Unknown Stop";

            Console.Write("Stop Type (Campsite/Fuel/Overlook/RestArea): ");
            string type = Console.ReadLine()?.Trim() ?? "RestArea";

            Console.Write("Distance from previous stop (miles): ");
            double.TryParse(Console.ReadLine(), out double dist);

            Console.Write("Minimum bridge/canopy clearance (feet): ");
            double.TryParse(Console.ReadLine(), out double clearance);

            var wp = new Waypoint(_nextWaypointId++, trip.TripId, loc, type, dist, clearance);
            trip.AddWaypoint(wp);
            Console.WriteLine($"Added waypoint: {wp}");
        }

        private static void HandleUpdateWaypoint()
        {
            HandleViewTrips();
            Console.Write("\nEnter Trip ID: ");
            if (!int.TryParse(Console.ReadLine(), out int tId)) return;

            Trip? trip = _trips.Find(t => t.TripId == tId);
            if (trip == null) return;

            Console.Write("Enter Waypoint ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int wpId)) return;

            Waypoint? wp = trip.Waypoints.Find(w => w.WaypointId == wpId);
            if (wp == null)
            {
                Console.WriteLine("Waypoint not found.");
                return;
            }

            Console.Write($"New Max Clearance in feet (current: {wp.MaxClearanceFeet:F1}): ");
            if (double.TryParse(Console.ReadLine(), out double newClearance))
            {
                wp.MaxClearanceFeet = newClearance;
                Console.WriteLine($"Updated: {wp}");
            }
        }

        private static void HandleDeleteTrip()
        {
            HandleViewTrips();
            Console.Write("\nEnter Trip ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int tId)) return;

            int removed = _trips.RemoveAll(t => t.TripId == tId);
            Console.WriteLine(removed > 0 ? "Trip deleted successfully." : "Trip ID not found.");
        }
    }
}