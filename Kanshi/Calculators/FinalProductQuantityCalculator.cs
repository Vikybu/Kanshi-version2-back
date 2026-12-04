namespace Kanshi.Calculators
{
    public static class FinalProductQuantityCalculator
    {
        public static int Calculate(
            decimal rawMaterialQuantity,
            decimal rawMaterialPerProduct,
            int quantityOfProduct)
        {
            if (rawMaterialPerProduct <= 0)
                throw new ArgumentException(
                    "La quantité de matière première par produit doit être supérieure à zéro.");

            if (quantityOfProduct <= 0)
                throw new ArgumentException(
                    "Le nombre de produits par barquette doit être supérieur à zéro.");

            decimal quantityOfProducts =
                rawMaterialQuantity / rawMaterialPerProduct;

            decimal quantityOfPackages =
                quantityOfProducts / quantityOfProduct;

            return (int)Math.Floor(quantityOfPackages);
        }
    }
}