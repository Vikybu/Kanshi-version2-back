
using Kanshi.DTOs;
using Kanshi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kanshi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RawMaterialController : ControllerBase
    {
        private readonly RawMaterialService _rawMaterialService;

        public RawMaterialController(
            RawMaterialService rawMaterialService)
        {
            _rawMaterialService = rawMaterialService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRawMaterials()
        {
            var list = await _rawMaterialService.GetAllRawMaterialsAsync();

            return Ok(list);
        }
    }
}
