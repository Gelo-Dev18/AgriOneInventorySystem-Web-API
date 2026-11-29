using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Products.Queries.GetProductLookUp
{
    public class GetProductLookUpQueryHandler
       : IRequestHandler<GetProductLookUpQuery, IReadOnlyCollection<ProductLookUpResponseDto>>
    {
        private readonly IProductRepository _productRepository;

        public GetProductLookUpQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IReadOnlyCollection<ProductLookUpResponseDto>> Handle(
            GetProductLookUpQuery request,
            CancellationToken cancellationToken)
        {
            var products = await _productRepository.GetAllAsync(cancellationToken);

            return products
                .Select(p => new ProductLookUpResponseDto(
                    p.Id,
                    p.ProductName,
                    p.UnitPrice,
                    p.DealerPrice,
                    p.SRP,
                    p.KgPerSack,
                    p.PricePerKg,
                    p.ReorderLevel,
                    p.imageFilePath
                ))
                .ToList();
        }
    }
}
