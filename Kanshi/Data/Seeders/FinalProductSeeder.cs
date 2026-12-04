
using Kanshi.Models;
using Microsoft.EntityFrameworkCore;

namespace Kanshi.Data.Seeders
{
    public static class FinalProductSeeder
    {
        public static async Task SeedAsync(KanshiDbContext context)
        {
            if (await context.FinalProducts.AnyAsync())
                return;

            var finalProducts = new List<FinalProduct>
            {
                new FinalProduct
                {
                    Name = "Barquette carottes râpées 250g",
                    Type = "Légumes",
                    QuantityofProduct = 250,
                    MeasurementUnit = "barq/min",
                    Reference = "PF01",
                    TheoreticalIndustrialPace = 12,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new FinalProduct
                {
                    Name = "Barquette choux rouge 200g",
                    Type = "Légumes",
                    QuantityofProduct = 200,
                    MeasurementUnit = "barq/min",
                    Reference = "PF02",
                    TheoreticalIndustrialPace = 12,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            context.FinalProducts.AddRange(finalProducts);

            await context.SaveChangesAsync();
        }
    }
}
