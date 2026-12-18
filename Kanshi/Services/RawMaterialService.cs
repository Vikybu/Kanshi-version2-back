using Kanshi.Models;
using Kanshi.Repositories;

namespace Kanshi.Services
{
    public class RawMaterialService
    {
        private readonly RawMaterialRepository _rawMaterialRepository;

        public RawMaterialService(
            RawMaterialRepository rawMaterialRepository)
        {
            _rawMaterialRepository = rawMaterialRepository;
        }

        public async Task<List<RawMaterialListDTO>> GetAllRawMaterialsAsync()
        {
            return await _rawMaterialRepository.GetRawMaterialListAsync();
        }
    }
}