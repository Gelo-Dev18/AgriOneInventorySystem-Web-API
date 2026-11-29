using AgriOneInventorySystem.Application.Common.Models;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Sale.Queries.GetSalesOverview
{
    public class GetSalesOverviewQueryHandler : IRequestHandler<GetSalesOverviewQuery, PagedResult<SalesOverviewResponseDto>>
    {
        private readonly ISalesRepository _salesRepository;
        public GetSalesOverviewQueryHandler(ISalesRepository salesRepository)
        {
            _salesRepository = salesRepository;
        }

        public async Task<PagedResult<SalesOverviewResponseDto>> Handle(GetSalesOverviewQuery query, CancellationToken cancellationToken)
        {
            var (summaries, totalCount) = await _salesRepository.SalesOverviewPaginationAsync(
                query.pagination.PageSize,
                query.pagination.PageNumber,
                cancellationToken);

            var items = summaries.Select(s => new SalesOverviewResponseDto(
                s.Date,
                s.TotalKgSold,
                s.TotalSales
            ));

            return new PagedResult<SalesOverviewResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = query.pagination.PageNumber,
                PageSize = query.pagination.PageSize
            };
        }
    }
}
