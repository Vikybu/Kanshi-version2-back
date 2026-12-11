using Kanshi.Models;
using Kanshi.Repositories;

namespace Kanshi.Services
{
    public class FinalProductService
    {
        private readonly FinalProductRepository _finalProductRepository;

        public FinalProductService(
            FinalProductRepository finalProductRepository)
        {
            _finalProductRepository = finalProductRepository;
        }

        public async Task<List<FinalProductListDTO>> GetAllFinalProductsAsync()
        {
            return await _finalProductRepository.GetFinalProductListAsync();
        }
    }
}