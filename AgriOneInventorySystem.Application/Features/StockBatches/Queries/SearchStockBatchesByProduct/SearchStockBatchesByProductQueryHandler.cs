
using AgriOneInventorySystem.Application.Features.Products;
using AgriOneInventorySystem.Application.Features.Suppliers;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.StockBatches.Queries.SearchStockBatchesByProduct
{
    public class SearchStockBatchesProductQueryHandler : IRequestHandler<SearchStockBatchesByProductQuery, IEnumerable<StockBatchResponseDto>>
    {
        private readonly IStockBatchesRepository _stockBatchesRepository;

        public SearchStockBatchesProductQueryHandler(IStockBatchesRepository stockBatchesRepository)
        {
            _stockBatchesRepository = stockBatchesRepository;
        }

        public async Task<IEnumerable<StockBatchResponseDto>> Handle(SearchStockBatchesByProductQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Search))
            {
                var all = await _stockBatchesRepository.GetAllAsync(cancellationToken);

                return all.Select(c => new StockBatchResponseDto(
                    c.Id,
                    c.QuantityReceived,
                    c.QuantityRemaining,
                    c.DateReceived,
                    c.ExpirationDate,
                    c.ProductId
                   
                ));
            }

            var category = await _stockBatchesRepository.SearchAsync(request.Search.Trim(), cancellationToken);

            return category.Select(c => new StockBatchResponseDto
            (
                c.Id,
                c.QuantityReceived,
                c.QuantityRemaining,
                c.DateReceived,
                c.ExpirationDate,
                c.ProductId
            ));
        }
    }
}
