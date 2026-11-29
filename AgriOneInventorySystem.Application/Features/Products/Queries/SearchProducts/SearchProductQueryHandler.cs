using AgriOneInventorySystem.Application.Features.Suppliers;
using AgriOneInventorySystem.Application.Features.Suppliers.Queries.SearchSupplier;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Products.Queries.SearchProducts
{
    public class SearchProductPagedQueryHandler : IRequestHandler<SearchProductPagedQuery, IEnumerable<SearchProductResponseDto>>
    {
        private readonly IProductRepository _productRepository;

        public SearchProductPagedQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<IEnumerable<SearchProductResponseDto>> Handle(SearchProductPagedQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Search))
            {
                var all = await _productRepository.GetAllAsync(cancellationToken);

                return all.Select(c => new SearchProductResponseDto(
                    c.Id,
                    c.ProductName,
                    c.UnitPrice,
                    c.DealerPrice,
                    c.SRP,
                    c.KgPerSack,
                    c.PricePerKg,
                    c.CategoryId,
                    c.Category.Name ?? "",
                    c.SupplierId,
                    c.Supplier?.Name ?? "",
                    c.ReorderLevel,
                    c.imageFilePath
                ));
            }

            var category = await _productRepository.SearchAsync(request.Search.Trim(), cancellationToken);

            return category.Select(c => new SearchProductResponseDto
            (
                c.Id,
                c.ProductName,
                c.UnitPrice,
                c.DealerPrice,
                c.SRP,
                c.KgPerSack,
                c.PricePerKg,
                c.CategoryId,
                c.Category.Name ?? "",
                c.SupplierId,
                c.Supplier?.Name ?? "",
                c.ReorderLevel,
                c.imageFilePath
            ));
        }
    }
}
