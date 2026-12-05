using System;
using System.Collections.Generic;

namespace StopPoint
{
    /// <summary>
    /// Console UI entry point wired to SQLite persistence via DatabaseHelper.
    /// </summary>
    internal class Program
    {
        private static readonly DatabaseHelper _db = new DatabaseHelper("stoppoint.db");

        private static void Main(string[] args)
        {
            _db.InitializeDatabase();
            SeedInitialDatabaseIfEmpty();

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

        private static void SeedInitialDatabaseIfEmpty()
        {
            if (_db.GetAllVehicles().Count > 0) return;

            var towRig = new TowRig(0, "Dodge Ram 1500 + 26ft Travel Trailer", 11.2, 26.0, 11.5, 11500, 26.0);
            var motorhome = new Motorhome(0, "Winnebago Vista 31B", 12.4, 80.0, 8.2, "Class A", true);

            _db.CreateVehicle(towRig);
            _db.CreateVehicle(motorhome);

            var sampleTrip = new Trip(0, "Outer Banks Coastal Run", towRig);
            _db.CreateTrip(sampleTrip);

            _db.AddWaypointToTrip(new Waypoint(0, sampleTrip.TripId, "Spartanburg, SC (Departure)", "RestArea", 0.0, 14.5));
            _db.AddWaypointToTrip(new Waypoint(0, sampleTrip.TripId, "Raleigh Travel Center", "Fuel", 215.0, 14.0));
            _db.AddWaypointToTrip(new Waypoint(0, sampleTrip.TripId, "Bodie Island Lighthouse Overlook", "Overlook", 185.5, 11.0));
            _db.AddWaypointToTrip(new Waypoint(0, sampleTrip.TripId, "Southern Shores Campground", "Campsite", 18.0, 13.5));
        }

        private static void DisplayMainMenu()
        {
            Console.WriteLine("\n==========================================");
            Console.WriteLine("       STOPPOINT RV TRIP PLANNER          ");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. View Saved Vehicles (SQLite READ)");
            Console.WriteLine("2. View All Trips & Clearance Checks (SQLite READ)");
            Console.WriteLine("3. Create New Trip (SQLite CREATE)");
            Console.WriteLine("4. Add Waypoint to Existing Trip (SQLite CREATE)");
            Console.WriteLine("5. Update Waypoint Clearance (SQLite UPDATE)");
            Console.WriteLine("6. Delete Trip (SQLite DELETE)");
            Console.WriteLine("0. Exit");
            Console.Write("Select an option: ");
        }

        private static void HandleViewVehicles()
        {
            Console.WriteLine("\n--- Saved Vehicles ---");
            foreach (Vehicle v in _db.GetAllVehicles())
            {
                Console.WriteLine(v.ToString());
            }
        }

        private static void HandleViewTrips()
        {
            Console.WriteLine("\n--- Planned Trips ---");
            List<Trip> trips = _db.GetAllTrips();
            if (trips.Count == 0)
            {
                Console.WriteLine("No trips found in SQLite database.");
                return;
            }

            foreach (Trip trip in trips)
            {
                Console.WriteLine($"\n{trip}");
                foreach (Waypoint wp in trip.Waypoints)
                {
                    Console.WriteLine($"   -> {wp}");
                }

                foreach (string alert in trip.CheckRouteClearances())
                {
                    Console.WriteLine($"   [!] {alert}");
                }
            }
        }

        private static void HandleCreateTrip()
        {
            Console.Write("\nEnter new trip name: ");
            string name = Console.ReadLine()?.Trim() ?? "Untitled Trip";

            HandleViewVehicles();
            Console.Write("Enter Vehicle ID to assign: ");
            if (!int.TryParse(Console.ReadLine(), out int vId)) return;

            Vehicle? selected = _db.GetAllVehicles().Find(v => v.VehicleId == vId);
            if (selected == null)
            {
                Console.WriteLine("Vehicle not found.");
                return;
            }

            var newTrip = new Trip(0, name, selected);
            _db.CreateTrip(newTrip);
            Console.WriteLine($"[SQLite INSERT] Created: {newTrip}");
        }

        private static void HandleAddWaypoint()
        {
            HandleViewTrips();
            Console.Write("\nEnter Trip ID to add a waypoint to: ");
            if (!int.TryParse(Console.ReadLine(), out int tId)) return;

            Trip? trip = _db.GetAllTrips().Find(t => t.TripId == tId);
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

            var wp = new Waypoint(0, trip.TripId, loc, type, dist, clearance);
            _db.AddWaypointToTrip(wp);
            Console.WriteLine($"[SQLite INSERT] Added: {wp}");
        }

        private static void HandleUpdateWaypoint()
        {
            HandleViewTrips();
            Console.Write("\nEnter Trip ID: ");
            if (!int.TryParse(Console.ReadLine(), out int tId)) return;

            Trip? trip = _db.GetAllTrips().Find(t => t.TripId == tId);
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
                bool updated = _db.UpdateWaypoint(wp);
                Console.WriteLine(updated ? $"[SQLite UPDATE] {wp}" : "Update failed.");
            }
        }

        private static void HandleDeleteTrip()
        {
            HandleViewTrips();
            Console.Write("\nEnter Trip ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int tId)) return;

            bool deleted = _db.DeleteTrip(tId);
            Console.WriteLine(deleted ? "[SQLite DELETE] Trip and associated waypoints removed." : "Trip ID not found.");
        }
    }
}