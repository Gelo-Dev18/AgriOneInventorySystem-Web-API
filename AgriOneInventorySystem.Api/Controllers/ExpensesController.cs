using AgriOneInventorySystem.Application.Common.Models;
using AgriOneInventorySystem.Application.Features.Expenses;
using AgriOneInventorySystem.Application.Features.Expenses.Commands.CreateExpenses;
using AgriOneInventorySystem.Application.Features.Expenses.Commands.DeleteExpenses;
using AgriOneInventorySystem.Application.Features.Expenses.Commands.UpdateExpenses;
using AgriOneInventorySystem.Application.Features.Expenses.Queries.GetExpenses;
using AgriOneInventorySystem.Application.Features.Expenses.Queries.GetExpensesById;
using AgriOneInventorySystem.Application.Features.Expenses.Queries.SearchExpenses;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AgriOneInventorySystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpensesController : ControllerBase
    {
        private readonly ISender _sender;
        public ExpensesController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<ActionResult<ExpensesResponseDto>> Create(CreateExpensesCommand command)
        {
            var result = await _sender.Send(command);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);

        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ExpensesResponseDto>> Update([FromRoute] int id, [FromBody] UpdateExpensesRequest request)
        {
            var result = await _sender.Send(new UpdateExpensesQuery(id, request.Category, request.Description, request.Date, request.Amount, request.Notes));

            return NoContent();

        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete([FromRoute] int id)
        {
            var result = await _sender.Send(new DeleteExpensesCommand(id));

            return NoContent();

        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<ExpensesResponseDto>>> GetAll([FromQuery] PaginationParameters pagination)
        {
            var result = await _sender.Send(new GetExpensesQuery(pagination));
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ExpensesResponseDto>> GetById(int id)
        {
            var result = await _sender.Send(new GetExpensesByIdQuery(id));

            return Ok(result);
        }

        [HttpGet("Search")]
        public async Task<ActionResult<ExpensesResponseDto>> Search(string? searchTerm)
        {
            var result = await _sender.Send(new SearchExpensesPagedQuery(searchTerm));

            return Ok(result);
        }
    }
}
