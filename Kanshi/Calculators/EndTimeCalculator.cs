namespace Kanshi.Calculators
{
    public static class EndTimeCalculator
    {
        public static DateTime Calculate(
            DateTime startTime,
            decimal rawMaterialQuantity,
            decimal machinePace)
        {
            if (machinePace <= 0)
                throw new ArgumentException(
                    "La cadence doit être supérieure à zéro.");

            decimal productionDuration =
                rawMaterialQuantity / machinePace;

            return startTime.AddHours((double)productionDuration);
        }
    }
}