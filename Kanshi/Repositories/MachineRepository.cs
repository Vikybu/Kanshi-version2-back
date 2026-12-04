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
    }
}