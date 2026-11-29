using AgriOneInventorySystem.Application.Common.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.StockMovements.Queries.GetStockMovementHistory
{
    public record GetStockMovementHistoryQuery(PaginationParameters pagination, string? Type)
            : IRequest<PagedResult<StockMovementResponseDto>>;
}
