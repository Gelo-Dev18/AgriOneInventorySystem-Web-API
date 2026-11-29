using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Dashboard.Queries
{
    public class GetDashboardSummaryQueryHandler: IRequestHandler<GetDashboardSummaryQuery, DashboardSummaryDto>
    {
        private readonly ISalesRepository _salesRepository;
        private readonly IStockBatchesRepository _stockBatchesRepository;

        public GetDashboardSummaryQueryHandler(
            ISalesRepository salesRepository,
            IStockBatchesRepository stockBatchesRepository)
        {
            _salesRepository = salesRepository;
            _stockBatchesRepository = stockBatchesRepository;
        }

        public async Task<DashboardSummaryDto> Handle(GetDashboardSummaryQuery request, CancellationToken cancellationToken)
        {
            var (yesterdayTotal, yesterdayItems, dayBeforeTotal, monthTotal, lastMonthTotal) =
                await _salesRepository.GetDashboardSalesDataAsync(cancellationToken);

            var (batchCount, unitCount) =
                await _stockBatchesRepository.GetStockReceivedThisMonthAsync(cancellationToken);


            return new DashboardSummaryDto(
                yesterdayTotal,
                yesterdayItems,
                batchCount,
                unitCount,
                monthTotal,
                PercentChange(yesterdayTotal, dayBeforeTotal),
                PercentChange(monthTotal, lastMonthTotal)
            );
        }

        private static decimal? PercentChange(decimal current, decimal previous)
        {
            if(previous == 0)
            {
                return null;
            }

            return Math.Round((current - previous) / previous * 100, 1);
        }
    }
}
