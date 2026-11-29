using System;

namespace StopPoint
{
    /// <summary>
    /// Abstract base class representing any RV or towing setup capable of route calculations.
    /// </summary>
    public abstract class Vehicle : IRouteCalculable
    {
        // Encapsulated properties with controlled setters
        public int VehicleId { get; set; }
        public string Name { get; set; }
        public double HeightFeet { get; set; }
        public double FuelTankGallons { get; set; }
        public double BaseMpg { get; set; }

        protected Vehicle(int vehicleId, string name, double heightFeet, double fuelTankGallons, double baseMpg)
        {
            if (baseMpg <= 0)
                throw new ArgumentException("Base MPG must be greater than zero.", nameof(baseMpg));

            VehicleId = vehicleId;
            Name = name;
            HeightFeet = heightFeet;
            FuelTankGallons = fuelTankGallons;
            BaseMpg = baseMpg;
        }

        /// <summary>
        /// Calculates gallons of fuel required for a given segment or trip distance.
        /// </summary>
        public virtual double CalculateFuelNeeded(double distanceMiles)
        {
            return Math.Round(distanceMiles / BaseMpg, 2);
        }

        /// <summary>
        /// Validates whether the vehicle safely clears a bridge or canopy height.
        /// </summary>
        public virtual bool ValidateClearance(double maxClearanceFeet)
        {
            return HeightFeet < maxClearanceFeet;
        }

        /// <summary>
        /// Forces derived vehicle classes to implement specialized summary formatting.
        /// </summary>
        public abstract string GetSummary();

        public override string ToString()
        {
            return $"[{VehicleId}] {Name} | Height: {HeightFeet:F1} ft | Tank: {FuelTankGallons:F1} gal | MPG: {BaseMpg:F1}";
        }
    }
}