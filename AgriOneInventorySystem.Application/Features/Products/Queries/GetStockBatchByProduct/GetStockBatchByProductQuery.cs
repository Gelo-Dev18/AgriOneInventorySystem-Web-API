using AgriOneInventorySystem.Application.Features.Products;
using AgriOneInventorySystem.Application.Features.StockBatches;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Products.Queries.GetStockBatchByProduct
{
    public record GetStockBatchByProductQuery(int ProductId) : IRequest<List<StockBatchResponseDto>>;


}
