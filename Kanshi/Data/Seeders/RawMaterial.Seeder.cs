
using Kanshi.Models;
using Microsoft.EntityFrameworkCore;

namespace Kanshi.Data.Seeders
{
    public static class RawMaterialSeeder
    {
        public static async Task SeedAsync(KanshiDbContext context)
        {
            if (await context.RawMaterials.AnyAsync())
                return;

            var rawMaterials = new List<RawMaterial>
            {
                new RawMaterial
                {
                    Name = "Carottes râpées",
                    Reference = "RM01",
                    Type = "Légumes",
                    MeasurementUnit = "g/min",
                    TheoreticalInductrialPace = 12,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new RawMaterial
                {
                    Name = "Choux rouge",
                    Reference = "RM02",
                    Type = "Légumes",
                    MeasurementUnit = "g/min",
                    TheoreticalInductrialPace = 12,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            context.RawMaterials.AddRange(rawMaterials);

            await context.SaveChangesAsync();
        }
    }
}
