namespace Kanshi.Calculators
{
    public static class EndTimeCalculator
    {
        public static DateTime Calculate(
            DateTime startTime,
            int finalProductQuantity,
            decimal machinePace)
        {
            Console.WriteLine("========== CALCUL DATE DE FIN ==========");
            Console.WriteLine($"DATE DE DÉBUT : {startTime:O}");
            Console.WriteLine($"QUANTITÉ DE PRODUITS FINIS : {finalProductQuantity}");
            Console.WriteLine($"CADENCE MACHINE : {machinePace} produits/minute");

            if (machinePace <= 0)
            {
                Console.WriteLine("ERREUR : La cadence doit être supérieure à zéro.");
                throw new ArgumentException(
                    "La cadence doit être supérieure à zéro.");
            }

            decimal productionDuration =
                (decimal)finalProductQuantity / machinePace;

            Console.WriteLine($"DURÉE DE PRODUCTION : {productionDuration} minutes");

            DateTime endTime =
                startTime.AddMinutes((double)productionDuration);

            Console.WriteLine($"DATE DE FIN CALCULÉE : {endTime:O}");
            Console.WriteLine("========================================");

            return endTime;
        }
    }
}