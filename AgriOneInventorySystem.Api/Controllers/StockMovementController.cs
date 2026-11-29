using AgriOneInventorySystem.Application.Common.Models;
using AgriOneInventorySystem.Application.Features.StockMovements;
using AgriOneInventorySystem.Application.Features.StockMovements.Queries.GetStockByProduct;
using AgriOneInventorySystem.Application.Features.StockMovements.Queries.GetStockMovementHistory;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgriOneInventorySystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockMovementController : ControllerBase
    {
        private readonly ISender _sender;
        public StockMovementController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<StockMovementResponseDto>>> GetAll([FromQuery] PaginationParameters pagination, [FromQuery] string? type)
        {
            var result = await _sender.Send(new GetStockMovementHistoryQuery(pagination, type));

            return Ok(result);
        }

        [HttpGet("product/{productId}")]
        public async Task<ActionResult<PagedResult<StockMovementResponseDto>>> GetByProduct(int productId, [FromQuery] PaginationParameters pagination)
        {
            var result = await _sender.Send(new GetStockByProductQuery(productId, pagination));
            return Ok(result);
        }

    }
}
