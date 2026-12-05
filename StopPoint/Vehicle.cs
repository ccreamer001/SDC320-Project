using System;

namespace StopPoint
{
    /// <summary>
    /// Abstract base class representing any RV or towing setup capable of route calculations.
    /// </summary>
    public abstract class Vehicle : IRouteCalculable
    {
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

        public virtual double CalculateFuelNeeded(double distanceMiles)
        {
            return Math.Round(distanceMiles / BaseMpg, 2);
        }

        public virtual bool ValidateClearance(double maxClearanceFeet)
        {
            return HeightFeet < maxClearanceFeet;
        }

        public abstract string GetSummary();

        public override string ToString()
        {
            return $"[{VehicleId}] {Name} | Height: {HeightFeet:F1} ft | Tank: {FuelTankGallons:F1} gal | MPG: {BaseMpg:F1}";
        }
    }
}