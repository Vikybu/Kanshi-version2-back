namespace Kanshi.DTOs
{
    public class OFCalculationRequest
    {
        public DateTime StartDate { get; set; }

        public decimal RawMaterialQuantity { get; set; }

        public decimal MachinePace { get; set; }

        public decimal QuantityOfProduct { get; set; }
    }
}