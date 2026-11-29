using AgriOneInventorySystem.Application.Common.Models;
using AgriOneInventorySystem.Application.Features.Products;
using AgriOneInventorySystem.Application.Features.Products.Commands.CreateProduct;
using AgriOneInventorySystem.Application.Features.Products.Commands.DeleteProduct;
using AgriOneInventorySystem.Application.Features.Products.Commands.UpdateProduct;
using AgriOneInventorySystem.Application.Features.Products.Queries.GetProductLookUp;
using AgriOneInventorySystem.Application.Features.Products.Queries.GetProducts;
using AgriOneInventorySystem.Application.Features.Products.Queries.GetProductsById;
using AgriOneInventorySystem.Application.Features.Products.Queries.SearchProducts;

using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AgriOneInventorySystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ISender _sender;
        public ProductController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<ActionResult<ProductResponseDto>> Create([FromForm] CreateProductCommand command)
        {
            var result = await _sender.Send(command);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);

        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ProductResponseDto>> Update([FromRoute] int id, [FromForm] UpdateProductRequest request)
        {
            var command = new UpdateProductCommand(
                id,
                request.ProductName,
                request.UnitPrice,
                request.DealerPrice,
                request.SRP,
                request.KgPerSack,
                request.PricePerKg,
                request.CategoryId,
                request.SupplierId,
                request.ReOrder,
                request.imageFile
            );

            var result = await _sender.Send(command);
            return NoContent();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductResponseDto>> GetById(int id)
        {
            var result = await _sender.Send(new GetProductByIdQuery(id));

            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<ProductResponseDto>>> GetAll([FromQuery] PaginationParameters paginationParameters)
        {
            var result = await _sender.Send(new GetProductQuery(paginationParameters));

            return Ok(result);
        }

        [HttpGet("Search")]
        public async Task<ActionResult<ProductResponseDto>> SearchProduct(string? searchTerm)
        {
            var result = await _sender.Send(new SearchProductPagedQuery(searchTerm));

            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _sender.Send(new DeleteProductCommand(id));

            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpGet("LookUp")]
        public async Task<ActionResult<IReadOnlyCollection<ProductLookUpResponseDto>>> GetLookUp()
        {
            var result = await _sender.Send(new GetProductLookUpQuery());
            return Ok(result);
        }
    }
}
