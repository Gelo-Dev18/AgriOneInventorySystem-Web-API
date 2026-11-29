using AgriOneInventorySystem.Application.Features.Dashboard;
using AgriOneInventorySystem.Application.Features.Dashboard.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AgriOneInventorySystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly ISender _sender;
        public DashboardController(ISender sender) => _sender = sender;

        [HttpGet("summary")]
        public async Task<ActionResult<DashboardSummaryDto>> GetSummary()
        {
            var result = await _sender.Send(new GetDashboardSummaryQuery());
            return Ok(result);
        }
    }
}
