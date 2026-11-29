using AgriOneInventorySystem.Application.Common.Models;
using AgriOneInventorySystem.Application.Features.Suppliers;
using AgriOneInventorySystem.Application.Features.Suppliers.Commands.CreateSupplier;
using AgriOneInventorySystem.Application.Features.Suppliers.Commands.DeleteSupplier;
using AgriOneInventorySystem.Application.Features.Suppliers.Commands.UpdateSupplier;
using AgriOneInventorySystem.Application.Features.Suppliers.Queries.GetSupplier;
using AgriOneInventorySystem.Application.Features.Suppliers.Queries.GetSupplierById;
using AgriOneInventorySystem.Application.Features.Suppliers.Queries.GetSupplierLookUp;
using AgriOneInventorySystem.Application.Features.Suppliers.Queries.SearchSupplier;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AgriOneInventorySystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierController : ControllerBase
    {
        private readonly ISender _sender;
        public SupplierController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<ActionResult<SupplierResponseDto>> Create([FromForm] CreateSupplierCommand command)
        {
            var result = await _sender.Send(command);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<SupplierResponseDto>> GetById(int id)
        {
            var result = await _sender.Send(new GetSupplierByIdQuery(id));

            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<SupplierResponseDto>> GetAll([FromQuery] PaginationParameters pagination)
        {
            var result = await _sender.Send(new GetSupplierQuery(pagination));

            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<SupplierResponseDto>> UpdateCategory([FromRoute] int id, [FromForm] UpdateSupplierRequest request)
        {
            var result = await _sender.Send(new UpdateSupplierCommand(id, request.Name, request.CompanyName, request.Address, request.Contact, request.Email, request.imageFile));

            return NoContent();

        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteCategory(int id)
        {
            var result = await _sender.Send(new DeleteSupplierCommand(id));

            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpGet("Search")]
        public async Task<ActionResult<SupplierResponseDto>> SearchSupplier(string? searchTerm)
        {
            var result = await _sender.Send(new SearchSupplierPagedQuery(searchTerm));

            return Ok(result);
        }

        [HttpGet("LookUp")]
        public async Task<ActionResult<IEnumerable<SupplierLookUpDto>>> GetSupplierLookUp()
        {
            var result = await _sender.Send(new GetSupplierLookUpQuery());

            return Ok(result);
        }
    }
}
