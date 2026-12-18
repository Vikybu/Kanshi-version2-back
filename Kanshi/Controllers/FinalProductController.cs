using Kanshi.DTOs;
using Kanshi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kanshi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FinalProductController : ControllerBase
    {
        private readonly FinalProductService _finalProductService;

        public FinalProductController(
            FinalProductService finalProductService)
        {
            _finalProductService = finalProductService;
        }

        [HttpGet]
        public async Task<IActionResult> GetFinalProducts()
        {
            var list = await _finalProductService.GetAllFinalProductsAsync();

            return Ok(list);
        }
    }
}
