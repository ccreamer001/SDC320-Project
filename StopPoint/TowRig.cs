namespace StopPoint
{
    /// <summary>
    /// Concrete derived class representing a tow vehicle paired with a travel trailer or fifth wheel.
    /// </summary>
    public class TowRig : Vehicle
    {
        public int TowingCapacityLbs { get; set; }
        public double TrailerLengthFeet { get; set; }

        public TowRig(
            int vehicleId,
            string name,
            double heightFeet,
            double fuelTankGallons,
            double baseMpg,
            int towingCapacityLbs,
            double trailerLengthFeet)
            : base(vehicleId, name, heightFeet, fuelTankGallons, baseMpg)
        {
            TowingCapacityLbs = towingCapacityLbs;
            TrailerLengthFeet = trailerLengthFeet;
        }

        public override string GetSummary()
        {
            return $"Tow Rig (Max Tow: {TowingCapacityLbs:N0} lbs, Trailer: {TrailerLengthFeet:F1} ft) - Max Range: {FuelTankGallons * BaseMpg:F0} mi";
        }

        public override string ToString()
        {
            return $"{base.ToString()} | {GetSummary()}";
        }
    }
}