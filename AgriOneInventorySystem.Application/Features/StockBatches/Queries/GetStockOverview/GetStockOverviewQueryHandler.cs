using AgriOneInventorySystem.Application.Common.Models;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.StockBatches.Queries.GetStockOverview
{
    public class GetStockOverviewQueryHandler : IRequestHandler<GetStockOverviewQuery, PagedResult<StockOverviewDto>>
    {
        private readonly IStockBatchesRepository _stockBatchesRepository;

        public GetStockOverviewQueryHandler(IStockBatchesRepository stockBatchesRepository)
        {
            _stockBatchesRepository = stockBatchesRepository;
        }

        public async Task<PagedResult<StockOverviewDto>> Handle(GetStockOverviewQuery query, CancellationToken cancellationToken)
        {
            var (product, totalCount) = await _stockBatchesRepository.StockBatchOverviewPaginationAsync(
                query.pagination.PageNumber,
                query.pagination.PageSize,
                cancellationToken);

            var items = product.Select(p =>
            {
                var currentStock = p.StockBatches.Sum(sb => sb.QuantityRemaining);
                
                var nearestExpiry = p.StockBatches
                    .Where(sb => sb.QuantityRemaining > 0)
                    .Select(sb => (DateTime?)sb.ExpirationDate)
                    .Min();

                var status = currentStock == 0 ? "OutOfStock"
                    : nearestExpiry != null && nearestExpiry <= DateTime.UtcNow.AddDays(30) ? "NearExpiry"
                    : currentStock <= p.ReorderLevel ? "LowStock"
                    : "InStock";

                return new StockOverviewDto
                (
                    p.Id,
                    p.ProductName,
                    p.ReorderLevel,
                    currentStock,
                    nearestExpiry,
                    status,
                    p.KgPerSack

                );
            });

            return new PagedResult<StockOverviewDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = query.pagination.PageNumber,
                PageSize = query.pagination.PageSize
            };



        }
    }
}
