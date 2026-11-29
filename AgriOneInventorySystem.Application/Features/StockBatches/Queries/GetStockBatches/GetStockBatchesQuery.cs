using AgriOneInventorySystem.Application.Common.Models;
using AgriOneInventorySystem.Application.Features.Products;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.StockBatches.Queries.GetStockBatches
{
    public record GetStockBatchesQuery(PaginationParameters pagination) : IRequest<PagedResult<StockBatchResponseDto>>;

}
