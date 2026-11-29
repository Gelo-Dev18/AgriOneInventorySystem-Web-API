using AgriOneInventorySystem.Application.Common.Models;
using AgriOneInventorySystem.Application.Features.Categories;
using AgriOneInventorySystem.Application.Features.Categories.Commands.CreateCategory;
using AgriOneInventorySystem.Application.Features.Categories.Commands.DeleteCategory;
using AgriOneInventorySystem.Application.Features.Categories.Commands.UpdateCategory;
using AgriOneInventorySystem.Application.Features.Categories.Queries.GetCategories;
using AgriOneInventorySystem.Application.Features.Categories.Queries.GetCategoriesById;
using AgriOneInventorySystem.Application.Features.Categories.Queries.GetCategoryLookup;
using AgriOneInventorySystem.Application.Features.Categories.Queries.SearchCategories;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AgriOneInventorySystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class CategoriesController : ControllerBase
    {
        private readonly ISender _sender;

        public CategoriesController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<ActionResult<CategoryResponseDto>> Create(CreateCategoryCommand command)
        {
            var result = await _sender.Send(command);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);

        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<CategoryResponseDto>>> GetAll([FromQuery] PaginationParameters pagination)
        {
            var result = await _sender.Send(new GetCategoriesQuery(pagination));

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CategoryResponseDto>> GetById(int id)
        {
            var result = await _sender.Send(new GetCategoriesByIdQuery(id));

            if(result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<CategoryResponseDto>> UpdateCategory(int id, UpdateCategoryRequest request)
        {
            //var command = new UpdateCategoryCommand(id, request.Name, request.Description);
            var result = await _sender.Send(new UpdateCategoryCommand(id, request.Name, request.Description));

            return NoContent();

        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteCategory(int id)
        {
            var result = await _sender.Send(new DeleteCategoryCommand(id));

            if(!result)
            {
                return NotFound();
            }

            return NoContent();

        }

        [HttpGet("Search")]
        public async Task<ActionResult> SearchCategories(string? searchTerm)
        {
            var result = await _sender.Send(new SearchCategoriesPagedQuery(searchTerm));

            return Ok(result);

        }

        [HttpGet("lookup")]
        public async Task<ActionResult<IEnumerable<CategoryLookUpDto>>> GetLookup()
        {
            var result = await _sender.Send(new GetCategoryLookupQuery());
            return Ok(result);
        }
    }
}
