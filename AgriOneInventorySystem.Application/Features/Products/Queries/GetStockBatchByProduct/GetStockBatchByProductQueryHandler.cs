using AgriOneInventorySystem.Application.Common.Exceptions;
using AgriOneInventorySystem.Application.Common.Models;
using AgriOneInventorySystem.Application.Features.StockBatches;
using AgriOneInventorySystem.Application.Features.StockBatches.Queries.GetStockBatches;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Products.Queries.GetStockBatchByProduct
{
    public class GetStockBatchesByProductQueryHandler
    : IRequestHandler<GetStockBatchByProductQuery, List<StockBatchResponseDto>>
    {
        private readonly IProductRepository _productRepository;

        public GetStockBatchesByProductQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<List<StockBatchResponseDto>> Handle(
            GetStockBatchByProductQuery request,
            CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdWithStockBatchesAsync(request.ProductId, cancellationToken);

            if (product == null)
                throw new NotFoundException("Product not found.");

            return product.StockBatches
                .OrderBy(sb => sb.DateReceived)
                .Select(sb => new StockBatchResponseDto(
                    sb.Id,
                    sb.QuantityReceived,
                    sb.QuantityRemaining,
                    sb.DateReceived,
                    sb.ExpirationDate,
                    sb.ProductId
                    )).ToList();




        }
    }
}
