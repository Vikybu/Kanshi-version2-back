
using Kanshi.DTOs;
using Kanshi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kanshi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductionOrdersController : ControllerBase
    {
        private readonly ProductionOrderService _productionOrderservice;

        public ProductionOrdersController(
            ProductionOrderService productionOrderService)
        {
            _productionOrderservice = productionOrderService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductionOrder(
            [FromBody] CreateProductionOrderRequest request)
        {
            try
            {
                var order = await _productionOrderservice.CreateProductionOrderAsync(
                    request.ProductionOrderNumber,
                    request.Status,
                    request.MachineId,
                    request.UsersId,
                    request.FinalProductId,
                    request.RawMaterialId,
                    request.RawMaterialQuantity,
                    request.StartTime
                );

                return CreatedAtAction(
                    nameof(CreateProductionOrder),
                    new { id = order.Id },
                    order
                );
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}
