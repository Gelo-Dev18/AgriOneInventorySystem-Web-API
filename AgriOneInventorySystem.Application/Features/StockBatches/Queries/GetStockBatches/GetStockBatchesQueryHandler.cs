using AgriOneInventorySystem.Application.Common.Models;
using AgriOneInventorySystem.Application.Features.Products;
using AgriOneInventorySystem.Application.Features.Suppliers;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.StockBatches.Queries.GetStockBatches
{
    public class GetStockBatchesQueryHandler : IRequestHandler<GetStockBatchesQuery, PagedResult<StockBatchResponseDto>>
    {
        private readonly IStockBatchesRepository _stockBatchesRepository;
        public GetStockBatchesQueryHandler(IStockBatchesRepository stockBatchesRepository)
        {
            _stockBatchesRepository = stockBatchesRepository;
        }
        public async Task<PagedResult<StockBatchResponseDto>> Handle(GetStockBatchesQuery query, CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _stockBatchesRepository.StockBatchPaginationAsync(
                query.pagination.PageNumber,
                query.pagination.PageSize,
                cancellationToken);

            return new PagedResult<StockBatchResponseDto>
            {
                Items = items.Select(s => new StockBatchResponseDto(s.Id, s.QuantityReceived, s.QuantityRemaining, s.DateReceived, s.ExpirationDate, s.ProductId)),
                TotalCount = totalCount,
                PageNumber = query.pagination.PageNumber,
                PageSize = query.pagination.PageSize
            };
        }
    }
}
