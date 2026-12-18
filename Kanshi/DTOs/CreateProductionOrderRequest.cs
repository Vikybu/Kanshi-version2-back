namespace Kanshi.DTOs
{
    public class CreateProductionOrderRequest
    {
        public string ProductionOrderNumber { get; set; } = null!;
        public int MachineId { get; set; }
        public int UsersId { get; set; }
        public int FinalProductId { get; set; }
        public int RawMaterialId { get; set; }
        public int RawMaterialQuantity { get; set; }
        public int FinalProductQuantity { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
