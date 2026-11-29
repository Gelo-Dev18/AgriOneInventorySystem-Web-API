using AgriOneInventorySystem.Application.Common.Models;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Products.Queries.GetProducts
{
    public class GetProductQueryHandler : IRequestHandler<GetProductQuery, PagedResult<ProductListDto>>
    {
        private readonly IProductRepository _productRepository;
        public GetProductQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<PagedResult<ProductListDto>> Handle(GetProductQuery query, CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _productRepository.ProductPaginationAsync(
                query.pagination.PageNumber,
                query.pagination.PageSize,
                cancellationToken);

            return new PagedResult<ProductListDto>
            {
                Items = items.Select(s => new ProductListDto(
                    Id: s.Id,
                    ProductName: s.ProductName,
                    UnitPrice: s.UnitPrice,
                    DealerPrice: s.DealerPrice,
                    SRP: s.SRP,
                    KgPerSack : s.KgPerSack,
                    PricePerKg : s.PricePerKg,
                    CategoryId: s.CategoryId,
                    CategoryName: s.Category?.Name ?? "",
                    SupplierId: s.SupplierId,
                    SupplierName: s.Supplier?.Name ?? "",
                    ReOrder: s.ReorderLevel,
                    ImageUrl: s.imageFilePath
                )),
                TotalCount = totalCount,
                PageNumber = query.pagination.PageNumber,
                PageSize = query.pagination.PageSize
            };
        }
    }
}
