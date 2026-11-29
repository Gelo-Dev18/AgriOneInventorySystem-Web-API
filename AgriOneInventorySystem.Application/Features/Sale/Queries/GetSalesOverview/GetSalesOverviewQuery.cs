using AgriOneInventorySystem.Application.Common.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Sale.Queries.GetSalesOverview
{
    public record GetSalesOverviewQuery(PaginationParameters pagination) : IRequest<PagedResult<SalesOverviewResponseDto>>;
    
}
