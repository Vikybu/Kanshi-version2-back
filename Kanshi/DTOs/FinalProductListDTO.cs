namespace Kanshi.Models
{
    public class FinalProductListDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Type { get; set; } = null!;
        public int QuantityOfProduct { get; set; }
    }
}