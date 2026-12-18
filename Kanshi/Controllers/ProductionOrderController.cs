
using Kanshi.DTOs;
using Kanshi.Services;
using Kanshi.Calculators;
using Microsoft.AspNetCore.Mvc;

namespace Kanshi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductionOrderController : ControllerBase
    {
        private readonly ProductionOrderService _productionOrderservice;

        public ProductionOrderController(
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
                    "notStarted",
                    request.MachineId,
                    request.UsersId,
                    request.FinalProductId,
                    request.RawMaterialId,
                    request.RawMaterialQuantity,
                    request.FinalProductQuantity,
                    request.StartTime,
                    request.EndTime
                );

                // On renvoie uniquement les propriétés nécessaires.
                // On évite ainsi les références circulaires Entity Framework.
                return CreatedAtAction(
                    nameof(CreateProductionOrder),
                    new { id = order.Id },
                    new
                    {
                        order.Id,
                        order.ProductionOrderNumber,
                        order.Status,
                        order.MachineId,
                        order.UsersId,
                        order.FinalProductId,
                        order.RawMaterialId,
                        order.RawMaterialQuantity,
                        order.TheoreticalFinalProductQuantity,
                        order.StartTime,
                        order.EndTime,
                        order.CreatedAt,
                        order.UpdatedAt
                    }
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

        [HttpPost("calculate")]
        public ActionResult<OFCalculationResponse> Calculate(
            [FromBody] OFCalculationRequest request)
        {
            try
            {
                Console.WriteLine($"Quantité matière première : {request.RawMaterialQuantity}");
                Console.WriteLine($"Poids par barquette : {request.QuantityOfProduct}");
                Console.WriteLine($"Cadence machine : {request.MachinePace}");

                var finalQuantity = FinalProductQuantityCalculator.Calculate(
                    request.RawMaterialQuantity,
                    request.QuantityOfProduct
                );

                var endDate = EndTimeCalculator.Calculate(
                    request.StartDate,
                    finalQuantity,
                    request.MachinePace
                );

                return Ok(new OFCalculationResponse
                {
                    EndDate = endDate,
                    FinalProductQuantity = finalQuantity
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok(new
            {
                message = "ProductionOrderController fonctionne !"
            });
        }
    }
}
