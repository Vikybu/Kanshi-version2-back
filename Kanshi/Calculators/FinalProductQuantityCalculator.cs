namespace Kanshi.Calculators
{
    public static class FinalProductQuantityCalculator
    {
        public static int Calculate(
            decimal rawMaterialQuantity,
            decimal quantityOfProduct)
        {
            if (quantityOfProduct <= 0)
                throw new ArgumentException(
                    "Le poids par barquette doit être supérieur à zéro.");

            return (int)Math.Floor(
                rawMaterialQuantity / quantityOfProduct
            );
        }
    }
}