
using Kanshi.Models;
using Microsoft.EntityFrameworkCore;

namespace Kanshi.Data.Seeders
{
    public static class MachineSeeder
    {
        public static async Task SeedAsync(KanshiDbContext context)
        {
            if (await context.Machines.AnyAsync())
                return;

            var machines = new List<Machine>
            {
                new Machine
                {
                    LongName = "Operculeuse 1",
                    ShortName = "OP01",
                    Pace = 12,
                    RawMaterialUsed = "Carottes râpées",
                    FinalProductProducted = "Barquette carottes râpées 250g",
                    IsActive = true,
                    Status = "Available",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Machine
                {
                    LongName = "Ooperculeuse 2",
                    ShortName = "OP02",
                    Pace = 14,
                    RawMaterialUsed = "Choux rouge",
                    FinalProductProducted = "Barquette choux rouge 200g",
                    IsActive = true,
                    Status = "Available",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            context.Machines.AddRange(machines);

            await context.SaveChangesAsync();
        }
    }
}
