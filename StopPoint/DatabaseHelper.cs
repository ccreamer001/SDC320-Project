using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace StopPoint
{
    /// <summary>
    /// Handles SQLite schema creation and CRUD operations for StopPoint entities.
    /// </summary>
    public class DatabaseHelper
    {
        private readonly string _connectionString;

        public DatabaseHelper(string dbPath = "stoppoint.db")
        {
            _connectionString = $"Data Source={dbPath}";
        }

        private SqliteConnection OpenConnection()
        {
            var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var pragma = conn.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            pragma.ExecuteNonQuery();
            return conn;
        }

        public void InitializeDatabase()
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Vehicles (
                    VehicleId INTEGER PRIMARY KEY AUTOINCREMENT,
                    VehicleType TEXT NOT NULL,
                    Name TEXT NOT NULL,
                    HeightFeet REAL NOT NULL,
                    FuelTankGallons REAL NOT NULL,
                    BaseMpg REAL NOT NULL,
                    RvClass TEXT NULL,
                    HasSlideOuts INTEGER NULL,
                    TowingCapacityLbs INTEGER NULL,
                    TrailerLengthFeet REAL NULL
                );

                CREATE TABLE IF NOT EXISTS Trips (
                    TripId INTEGER PRIMARY KEY AUTOINCREMENT,
                    TripName TEXT NOT NULL,
                    VehicleId INTEGER NOT NULL,
                    CreatedDate TEXT NOT NULL,
                    FOREIGN KEY (VehicleId) REFERENCES Vehicles(VehicleId)
                );

                CREATE TABLE IF NOT EXISTS Waypoints (
                    WaypointId INTEGER PRIMARY KEY AUTOINCREMENT,
                    TripId INTEGER NOT NULL,
                    LocationName TEXT NOT NULL,
                    StopType TEXT NOT NULL,
                    DistanceFromPrevMiles REAL NOT NULL,
                    MaxClearanceFeet REAL NOT NULL,
                    FOREIGN KEY (TripId) REFERENCES Trips(TripId) ON DELETE CASCADE
                );";
            cmd.ExecuteNonQuery();
        }

        public int CreateVehicle(Vehicle vehicle)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Vehicles
                    (VehicleType, Name, HeightFeet, FuelTankGallons, BaseMpg, RvClass, HasSlideOuts, TowingCapacityLbs, TrailerLengthFeet)
                VALUES
                    (@type, @name, @height, @tank, @mpg, @rvClass, @slideOuts, @towCap, @trailerLen);
                SELECT last_insert_rowid();";

            string vType = vehicle is Motorhome ? "Motorhome" : "TowRig";
            cmd.Parameters.AddWithValue("@type", vType);
            cmd.Parameters.AddWithValue("@name", vehicle.Name);
            cmd.Parameters.AddWithValue("@height", vehicle.HeightFeet);
            cmd.Parameters.AddWithValue("@tank", vehicle.FuelTankGallons);
            cmd.Parameters.AddWithValue("@mpg", vehicle.BaseMpg);

            if (vehicle is Motorhome mh)
            {
                cmd.Parameters.AddWithValue("@rvClass", mh.RvClass);
                cmd.Parameters.AddWithValue("@slideOuts", mh.HasSlideOuts ? 1 : 0);
                cmd.Parameters.AddWithValue("@towCap", DBNull.Value);
                cmd.Parameters.AddWithValue("@trailerLen", DBNull.Value);
            }
            else if (vehicle is TowRig tr)
            {
                cmd.Parameters.AddWithValue("@rvClass", DBNull.Value);
                cmd.Parameters.AddWithValue("@slideOuts", DBNull.Value);
                cmd.Parameters.AddWithValue("@towCap", tr.TowingCapacityLbs);
                cmd.Parameters.AddWithValue("@trailerLen", tr.TrailerLengthFeet);
            }
            else
            {
                cmd.Parameters.AddWithValue("@rvClass", DBNull.Value);
                cmd.Parameters.AddWithValue("@slideOuts", DBNull.Value);
                cmd.Parameters.AddWithValue("@towCap", DBNull.Value);
                cmd.Parameters.AddWithValue("@trailerLen", DBNull.Value);
            }

            int newId = Convert.ToInt32(cmd.ExecuteScalar());
            vehicle.VehicleId = newId;
            return newId;
        }

        public List<Vehicle> GetAllVehicles()
        {
            var list = new List<Vehicle>();
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Vehicles ORDER BY VehicleId;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int id = reader.GetInt32(reader.GetOrdinal("VehicleId"));
                string vType = reader.GetString(reader.GetOrdinal("VehicleType"));
                string name = reader.GetString(reader.GetOrdinal("Name"));
                double height = reader.GetDouble(reader.GetOrdinal("HeightFeet"));
                double tank = reader.GetDouble(reader.GetOrdinal("FuelTankGallons"));
                double mpg = reader.GetDouble(reader.GetOrdinal("BaseMpg"));

                if (vType == "Motorhome")
                {
                    string rvClass = reader.IsDBNull(reader.GetOrdinal("RvClass")) ? "Class C" : reader.GetString(reader.GetOrdinal("RvClass"));
                    bool slideOuts = !reader.IsDBNull(reader.GetOrdinal("HasSlideOuts")) && reader.GetInt32(reader.GetOrdinal("HasSlideOuts")) == 1;
                    list.Add(new Motorhome(id, name, height, tank, mpg, rvClass, slideOuts));
                }
                else
                {
                    int towCap = reader.IsDBNull(reader.GetOrdinal("TowingCapacityLbs")) ? 0 : reader.GetInt32(reader.GetOrdinal("TowingCapacityLbs"));
                    double trailerLen = reader.IsDBNull(reader.GetOrdinal("TrailerLengthFeet")) ? 0.0 : reader.GetDouble(reader.GetOrdinal("TrailerLengthFeet"));
                    list.Add(new TowRig(id, name, height, tank, mpg, towCap, trailerLen));
                }
            }
            return list;
        }

        public int CreateTrip(Trip trip)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Trips (TripName, VehicleId, CreatedDate)
                VALUES (@name, @vid, @date);
                SELECT last_insert_rowid();";

            cmd.Parameters.AddWithValue("@name", trip.TripName);
            cmd.Parameters.AddWithValue("@vid", trip.AssignedVehicle.VehicleId);
            cmd.Parameters.AddWithValue("@date", DateTime.UtcNow.ToString("o"));

            int newId = Convert.ToInt32(cmd.ExecuteScalar());
            trip.TripId = newId;
            return newId;
        }

        public int AddWaypointToTrip(Waypoint wp)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Waypoints (TripId, LocationName, StopType, DistanceFromPrevMiles, MaxClearanceFeet)
                VALUES (@tid, @loc, @type, @dist, @clear);
                SELECT last_insert_rowid();";

            cmd.Parameters.AddWithValue("@tid", wp.TripId);
            cmd.Parameters.AddWithValue("@loc", wp.LocationName);
            cmd.Parameters.AddWithValue("@type", wp.StopType);
            cmd.Parameters.AddWithValue("@dist", wp.DistanceFromPrevMiles);
            cmd.Parameters.AddWithValue("@clear", wp.MaxClearanceFeet);

            int newId = Convert.ToInt32(cmd.ExecuteScalar());
            wp.WaypointId = newId;
            return newId;
        }

        public List<Trip> GetAllTrips()
        {
            var vehicles = GetAllVehicles();
            var vehicleMap = new Dictionary<int, Vehicle>();
            foreach (var v in vehicles) vehicleMap[v.VehicleId] = v;

            var trips = new List<Trip>();
            using var conn = OpenConnection();

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT TripId, TripName, VehicleId FROM Trips ORDER BY TripId;";
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int tId = reader.GetInt32(0);
                    string tName = reader.GetString(1);
                    int vId = reader.GetInt32(2);
                    if (vehicleMap.TryGetValue(vId, out var veh))
                    {
                        trips.Add(new Trip(tId, tName, veh));
                    }
                }
            }

            foreach (var trip in trips)
            {
                using var wpCmd = conn.CreateCommand();
                wpCmd.CommandText = @"
                    SELECT WaypointId, TripId, LocationName, StopType, DistanceFromPrevMiles, MaxClearanceFeet
                    FROM Waypoints
                    WHERE TripId = @tid
                    ORDER BY WaypointId;";
                wpCmd.Parameters.AddWithValue("@tid", trip.TripId);

                using var wpReader = wpCmd.ExecuteReader();
                while (wpReader.Read())
                {
                    trip.AddWaypoint(new Waypoint(
                        wpReader.GetInt32(0),
                        wpReader.GetInt32(1),
                        wpReader.GetString(2),
                        wpReader.GetString(3),
                        wpReader.GetDouble(4),
                        wpReader.GetDouble(5)
                    ));
                }
            }

            return trips;
        }

        public bool UpdateWaypoint(Waypoint wp)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE Waypoints
                SET LocationName = @loc,
                    StopType = @type,
                    DistanceFromPrevMiles = @dist,
                    MaxClearanceFeet = @clear
                WHERE WaypointId = @wid;";

            cmd.Parameters.AddWithValue("@loc", wp.LocationName);
            cmd.Parameters.AddWithValue("@type", wp.StopType);
            cmd.Parameters.AddWithValue("@dist", wp.DistanceFromPrevMiles);
            cmd.Parameters.AddWithValue("@clear", wp.MaxClearanceFeet);
            cmd.Parameters.AddWithValue("@wid", wp.WaypointId);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteTrip(int tripId)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Trips WHERE TripId = @tid;";
            cmd.Parameters.AddWithValue("@tid", tripId);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}