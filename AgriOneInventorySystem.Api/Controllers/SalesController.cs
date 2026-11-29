using AgriOneInventorySystem.Application.Common.Models;
using AgriOneInventorySystem.Application.Features.Sale;
using AgriOneInventorySystem.Application.Features.Sale.Commands.CreateDailySales;
using AgriOneInventorySystem.Application.Features.Sale.Queries.GetSalesByDate;
using AgriOneInventorySystem.Application.Features.Sale.Queries.GetSalesOverview;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgriOneInventorySystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly ISender _sender;
        public SalesController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet("Overview")]
        public async Task<ActionResult<SalesOverviewResponseDto>> GetAllSales([FromQuery] PaginationParameters paginationParameters)
        {
            var result = await _sender.Send(new GetSalesOverviewQuery(paginationParameters));

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<List<SalesResponseDto>>> Create([FromBody]CreateDailySalesCommand command)
        {
            var result = await _sender.Send(command);

            return Ok(result);
        }

        [HttpGet("date/{date}")]
        public async Task<ActionResult<SalesByDateResponseDto>> GetSalesByDate(DateTime date)
        {
            var result = await _sender.Send(new GetSalesByDateQuery(date));

            return Ok(result);
        }


    }
}
