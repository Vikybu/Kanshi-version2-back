using Kanshi.Data;
using Kanshi.Models;
using Microsoft.EntityFrameworkCore;

namespace Kanshi.Repositories
{
    public class MachineRepository
    {
        private readonly KanshiDbContext _context;

        public MachineRepository(KanshiDbContext context)
        {
            _context = context;
        }

        public async Task<Machine?> GetByIdAsync(int machineId)
        {
            return await _context.Machines
                .FirstOrDefaultAsync(m => m.Id == machineId);
        }

        public async Task<List<MachineListDTO>> GetMachineListAsync()
        {
            return await _context.Machines
                .Select(rm => new MachineListDTO
                {
                    Id = rm.Id,
                    ShortName = rm.ShortName,
                    LongName = rm.LongName,
                    Pace = rm.Pace
                })
                .ToListAsync();
        }
    }
}