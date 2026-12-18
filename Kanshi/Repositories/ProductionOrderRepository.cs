using Kanshi.Data;
using Kanshi.Models;

namespace Kanshi.Repositories
{
    public class ProductionOrderRepository
    {
        private readonly KanshiDbContext _context;

        public ProductionOrderRepository(KanshiDbContext context)
        {
            _context = context;
        }

        public async Task<ProductionOrder> CreateAsync(ProductionOrder order)
        {
            _context.ProductionOrders.Add(order);

            await _context.SaveChangesAsync();

            return order;
        }
    }
}