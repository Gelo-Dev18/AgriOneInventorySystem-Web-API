using AgriOneInventorySystem.Application.Common.Models;
using AgriOneInventorySystem.Application.Features.Products.Queries.GetStockBatchByProduct;
using AgriOneInventorySystem.Application.Features.StockBatches;
using AgriOneInventorySystem.Application.Features.StockBatches.Commands.ReceiveStock;
using AgriOneInventorySystem.Application.Features.StockBatches.Queries.GetStockBatches;
using AgriOneInventorySystem.Application.Features.StockBatches.Queries.GetStockOverview;
using AgriOneInventorySystem.Application.Features.StockBatches.Queries.SearchStockBatchesByProduct;

using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AgriOneInventorySystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockBatchController : ControllerBase
    {
        private readonly ISender _sender;
        public StockBatchController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<ActionResult<StockBatchResponseDto>> Create([FromForm] ReceiveStockCommand command)
        {
            var result = await _sender.Send(command);

            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<StockBatchResponseDto>> GetAll([FromQuery] PaginationParameters pagination)
        {
            var result = await _sender.Send(new GetStockBatchesQuery(pagination));

            return Ok(result);
        }

        [HttpGet("Overview")]
        public async Task<ActionResult<StockBatchResponseDto>> GetOverview([FromQuery] PaginationParameters pagination)
        {
            var result = await _sender.Send(new GetStockOverviewQuery(pagination));

            return Ok(result);
        }

        [HttpGet("product/{productId}")]
        public async Task<ActionResult<List<StockBatchResponseDto>>> GetByProduct(int productId)
        {
            var result = await _sender.Send(new GetStockBatchByProductQuery(productId));

            return Ok(result);
        }

        [HttpGet("Search")]
        public async Task<ActionResult<StockBatchResponseDto>> SearchSupplier(string? searchTerm)
        {
            var result = await _sender.Send(new SearchStockBatchesByProductQuery(searchTerm));

            return Ok(result);
        }
    }
}
