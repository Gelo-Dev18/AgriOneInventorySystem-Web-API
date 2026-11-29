using AgriOneInventorySystem.Application.Features.Products;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.StockBatches.Queries.SearchStockBatchesByProduct
{
    public record SearchStockBatchesByProductQuery(string Search) : IRequest<IEnumerable<StockBatchResponseDto>>;
}
