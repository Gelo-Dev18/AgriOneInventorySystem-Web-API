using AgriOneInventorySystem.Domain.Entities;
using AgriOneInventorySystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Domain.Interfaces
{
    public interface ISalesRepository
    {
        Task<(IEnumerable<DailySalesSummary> Items, int TotalCount)> SalesOverviewPaginationAsync(int pageSize, int pageNumber, CancellationToken cancellationToken);
        void AddRange();
        void Add(Sales sales);
        Task SaveChangesAsync(CancellationToken cancellationToken);
        Task<IEnumerable<Sales>> GetSalesByDateAsync(DateTime Date, CancellationToken cancellationToken);
        
        //For Dashboard
        Task<(decimal YesterdayTotal, decimal YesterdayItems, decimal DayBeforeTotal, decimal MonthTotal, decimal LastMonthSamePeriodTotal)> GetDashboardSalesDataAsync(CancellationToken cancellationToken);
    }
}
