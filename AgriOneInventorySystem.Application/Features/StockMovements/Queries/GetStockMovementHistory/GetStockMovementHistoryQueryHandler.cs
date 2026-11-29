using AgriOneInventorySystem.Application.Common.Models;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.StockMovements.Queries.GetStockMovementHistory
{
    public class GetStockMovementHistoryQueryHandler : IRequestHandler<GetStockMovementHistoryQuery, PagedResult<StockMovementResponseDto>>
    {
        private readonly IStockMovementRepository _stockMovementRepository;
        public GetStockMovementHistoryQueryHandler(IStockMovementRepository stockMovementRepository)
        {
            _stockMovementRepository = stockMovementRepository;
        }

        public async Task<PagedResult<StockMovementResponseDto>> Handle(GetStockMovementHistoryQuery query, CancellationToken cancellationToken)
        {
            var (history, totalCount) = await _stockMovementRepository.StockMovementPaginationAsync(
                    query.pagination.PageNumber,
                    query.pagination.PageSize,
                    query.Type,
                    cancellationToken);

            var items = history.Select(sm => new StockMovementResponseDto(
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
