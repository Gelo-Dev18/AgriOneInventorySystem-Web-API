using AgriOneInventorySystem.Application.Common.Models;

using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.StockMovements.Queries.GetStockByProduct
{
    public class GetStockByProductQueryHandler : IRequestHandler<GetStockByProductQuery, PagedResult<StockMovementResponseDto>>
    {
        private readonly IStockMovementRepository _stockMovementRepository;
        public GetStockByProductQueryHandler(IStockMovementRepository stockMovementRepository)
        {
            _stockMovementRepository = stockMovementRepository;
        }

        public async Task<PagedResult<StockMovementResponseDto>> Handle(GetStockByProductQuery query, CancellationToken cancellationToken)
        {
            var (byProducts, totalCount) = await _stockMovementRepository.StockMovementByProductPaginationAsync(
                query.productId,
                query.pagination.PageNumber,
                query.pagination.PageSize,
                cancellationToken);

            var items = byProducts.Select(sm => new StockMovementResponseDto(
                    sm.Id,
                    sm.ProductId,
                    sm.Product.ProductName,
                    sm.Type,
                    sm.Quantity,
                    sm.Date,
                    sm.StockBatch.DateReceived,
                    sm.ReferenceId,
                    sm.Product.KgPerSack
                )).ToList();

            return new PagedResult<StockMovementResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageSize = query.pagination.PageSize,
                PageNumber = query.pagination.PageNumber
            };

        }
    }
}
