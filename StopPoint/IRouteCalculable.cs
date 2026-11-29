namespace StopPoint
{
    /// <summary>
    /// Behavioral contract for route fuel estimation and clearance validation.
    /// </summary>
    public interface IRouteCalculable
    {
        double CalculateFuelNeeded(double distanceMiles);
        bool ValidateClearance(double maxClearanceFeet);
    }
}