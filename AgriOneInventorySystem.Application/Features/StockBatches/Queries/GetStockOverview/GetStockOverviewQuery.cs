using AgriOneInventorySystem.Application.Common.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.StockBatches.Queries.GetStockOverview
{
    public record GetStockOverviewQuery(PaginationParameters pagination) : IRequest<PagedResult<StockOverviewDto>>;

}
