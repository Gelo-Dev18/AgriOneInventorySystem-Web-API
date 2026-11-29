using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Dashboard
{
    public record DashboardSummaryDto(
        decimal YesterdaySales,
        decimal ItemsSoldYesterday,
        int StockBatchesReceivedThisMonth,
        decimal StockUnitsReceivedThisMonth,
        decimal ThisMonthSales,
        decimal? YesterdaySalesChangePercent, 
        decimal? ThisMonthSalesChangePercent   
    );
}
