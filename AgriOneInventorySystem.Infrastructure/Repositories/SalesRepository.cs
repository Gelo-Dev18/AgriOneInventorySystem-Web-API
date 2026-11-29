using AgriOneInventorySystem.Application.Features.Sale;
using AgriOneInventorySystem.Domain.Entities;
using AgriOneInventorySystem.Domain.Interfaces;
using AgriOneInventorySystem.Domain.Models;
using AgriOneInventorySystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Infrastructure.Repositories
{
    public class SalesRepository : ISalesRepository
    {
        private readonly AgriOneInventorySystemDbContext _context;
        public SalesRepository(AgriOneInventorySystemDbContext context)
        {
            _context = context;
        }

        public void AddRange()
        {
            _context.AddRange();
        }

        public void Add(Sales sales)
        {
            _context.Sales.Add(sales);
        }

        //public async Task<(IEnumerable<DailySalesSummary> Items, int TotalCount)> SalesOverviewPaginationAsync(int pageSize, int pageNumber, CancellationToken cancellationToken)
        //{

        //    var grouped = _context.Sales
        //        .GroupBy(s => s.Date.Date)
        //        .Select(g => new DailySalesSummary(
        //            g.Key,
        //            g.Sum(s => s.QuantitySold),
        //            g.Sum(s => s.QuantitySold * s.PriceAtSaleTime)
        //        )).OrderByDescending(x => x.Date);

        //    var totalCount = await grouped.CountAsync(cancellationToken);

        //    var items = await grouped
        //        .Skip((pageNumber - 1) * pageSize)
        //        .Take(pageSize)
        //        .ToListAsync(cancellationToken);

        //    return (items, totalCount);

        //}


        //FIXED
        public async Task<(IEnumerable<DailySalesSummary> Items, int TotalCount)> SalesOverviewPaginationAsync(
        int pageSize, int pageNumber, CancellationToken cancellationToken)
        {
            var grouped = _context.Sales
                .GroupBy(s => s.Date.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    TotalKg = g.Sum(s => s.QuantitySold),
                    TotalAmount = g.Sum(s => s.TotalAmount)
                });

            var totalCount = await grouped.CountAsync(cancellationToken);

            var page = await grouped
                .OrderByDescending(x => x.Date)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var items = page
                .Select(x => new DailySalesSummary(x.Date, x.TotalKg, x.TotalAmount))
                .ToList();

            return (items, totalCount);
        }
        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        //public async Task<IEnumerable<Sales>> GetSalesByDateAsync(DateTime Date, CancellationToken cancellationToken)
        //{
        //    return await _context.Sales
        //        .Include(s => s.Product)
        //        .Where(s => s.Date == Date)
        //        .OrderBy(p => p.Product.ProductName)
        //        .ToListAsync(cancellationToken);
        //}

        //FIXED
        public async Task<IEnumerable<Sales>> GetSalesByDateAsync(DateTime date, CancellationToken cancellationToken)
        {
            var start = DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
            var end = start.AddDays(1);

            return await _context.Sales
                .Include(s => s.Product)
                .Where(s => s.Date >= start && s.Date < end)
                .OrderBy(s => s.Product.ProductName)
                .ToListAsync(cancellationToken);
        }


        //FOR ADMIN DASBOARD
        public async Task<(decimal YesterdayTotal, decimal YesterdayItems, decimal DayBeforeTotal, decimal MonthTotal, decimal LastMonthSamePeriodTotal)>GetDashboardSalesDataAsync(CancellationToken cancellationToken)
        {
            //FOr Philippine Date
            var today = DateTime.SpecifyKind(DateTime.UtcNow.AddHours(8).Date, DateTimeKind.Utc);
            var yesterday = DateTime.UtcNow.Date.AddDays(-1);
            var dayBefore = DateTime.UtcNow.Date.AddDays(-2);

            var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var lastMonthStart = monthStart.AddMonths(-1);

            var lastMonthSameEnd = lastMonthStart.AddDays(today.Day);
            if(lastMonthSameEnd > monthStart)
            {
                lastMonthSameEnd = monthStart;
            }

            var sales = await _context.Sales
                .Where(s => s.Date >= monthStart)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            decimal Total(IEnumerable<Sales> list) => list.Sum(s => s.TotalAmount);

            var yesterdaySales = sales.Where(s => s.Date.Date == yesterday).ToList();
            var dayBeforeSales = sales.Where(s => s.Date.Date == dayBefore).ToList();
            var thisMonthSales = sales.Where(s => s.Date >= monthStart).ToList();
            var lastMonthSales = sales.Where(s => s.Date >= lastMonthStart && s.Date < lastMonthSameEnd).ToList();

            return (
                Total(yesterdaySales),
                yesterdaySales.Sum(s => s.QuantitySold),
                Total(dayBeforeSales),
                Total(thisMonthSales),
                Total(lastMonthSales)
            );
        }
    }
}
