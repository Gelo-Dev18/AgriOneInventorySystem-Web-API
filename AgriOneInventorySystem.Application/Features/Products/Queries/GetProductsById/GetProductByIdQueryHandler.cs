using AgriOneInventorySystem.Application.Common.Exceptions;
using AgriOneInventorySystem.Application.Features.Suppliers;
using AgriOneInventorySystem.Application.Features.Suppliers.Queries.GetSupplierById;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Products.Queries.GetProductsById
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductResponseDto>
    {

        private readonly IProductRepository _productRepository;
        public GetProductByIdQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductResponseDto> Handle(GetProductByIdQuery command, CancellationToken cancellationToken)
        {
            var productId = await _productRepository.GetByIdAsync(command.Id, cancellationToken);

            if (productId is null)
            {
                return null;
            }

            return new ProductResponseDto
            (
                productId.Id,
                productId.ProductName,
                productId.UnitPrice,
                productId.DealerPrice,
                productId.SRP,
                productId.KgPerSack,
                productId.PricePerKg,
                productId.ReorderLevel,
                productId.CategoryId,
                productId.SupplierId,
                productId.imageFilePath
            );

        }
    }
}
