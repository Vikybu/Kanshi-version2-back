using Kanshi.DTOs;
using Kanshi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kanshi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MachineController : ControllerBase
    {
        private readonly MachineService _machineService;

        public MachineController(
            MachineService machineService)
        {
            _machineService = machineService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMachines()
        {
            var list = await _machineService.GetAllMachinesAsync();

            return Ok(list);
        }
    }
}
