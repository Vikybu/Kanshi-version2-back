
using Kanshi.Data;
using Kanshi.Models;
using Microsoft.EntityFrameworkCore;

namespace Kanshi.Repositories
{
    public class RawMaterialRepository
    {
        private readonly KanshiDbContext _context;

        public RawMaterialRepository(KanshiDbContext context)
        {
            _context = context;
        }

        public async Task<RawMaterial?> GetByIdAsync(int rawMaterialId)
        {
            return await _context.RawMaterials
                .FirstOrDefaultAsync(r => r.Id == rawMaterialId);
        }
    }
}
