using Kanshi.Data;
using Kanshi.Models;
using Microsoft.EntityFrameworkCore;

public class FinalProductRepository
{
    private readonly KanshiDbContext _context;

    public FinalProductRepository(KanshiDbContext context)
    {
        _context = context;
    }

    public async Task<FinalProduct?> GetByIdAsync(int finalProductId)
    {
        return await _context.FinalProducts
            .FirstOrDefaultAsync(f => f.Id == finalProductId);
    }
}