using AgriOneInventorySystem.Application.Common.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.StockMovements.Queries.GetStockByProduct
{
    public record GetStockByProductQuery(int productId, PaginationParameters pagination) : IRequest<PagedResult<StockMovementResponseDto>>;
    
}
