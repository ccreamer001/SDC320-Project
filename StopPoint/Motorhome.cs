namespace StopPoint
{
    /// <summary>
    /// Concrete derived class representing a self-propelled motorhome (Class A, B, or C).
    /// </summary>
    public class Motorhome : Vehicle
    {
        public string RvClass { get; set; }
        public bool HasSlideOuts { get; set; }

        public Motorhome(
            int vehicleId,
            string name,
            double heightFeet,
            double fuelTankGallons,
            double baseMpg,
            string rvClass,
            bool hasSlideOuts)
            : base(vehicleId, name, heightFeet, fuelTankGallons, baseMpg)
        {
            RvClass = rvClass;
            HasSlideOuts = hasSlideOuts;
        }

        public override string GetSummary()
        {
            string slideStatus = HasSlideOuts ? "With Slide-Outs" : "No Slide-Outs";
            return $"Motorhome ({RvClass}, {slideStatus}) - Max Range: {FuelTankGallons * BaseMpg:F0} mi";
        }

        public override string ToString()
        {
            return $"{base.ToString()} | {GetSummary()}";
        }
    }
}