using AgriOneInventorySystem.Application.Features.StockBatches;
using AgriOneInventorySystem.Domain.Entities;
using AgriOneInventorySystem.Domain.Interfaces;
using AgriOneInventorySystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Infrastructure.Repositories
{
    public class StockBatchesRepository : IStockBatchesRepository
    {
        private readonly AgriOneInventorySystemDbContext _context;
        public StockBatchesRepository(AgriOneInventorySystemDbContext context)
        {
            _context = context;   
        }
        public void Add(StockBatch stockBatch)
        {
            _context.StockBatches.Add(stockBatch);
        }
        public void Update(StockBatch stockBatch)
        {
            _context.StockBatches.Update(stockBatch);
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.StockBatches
                    .AsNoTracking()
                    .AnyAsync(sb => sb.Id == id);
        }

        public async Task<IEnumerable<StockBatch>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.StockBatches
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<StockBatch>> GetAvailableBatchesByProductAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.StockBatches
                .Where(sb => sb.ProductId == id && sb.QuantityRemaining > 0)
                .OrderBy(sb => sb.DateReceived)
                .ToListAsync(cancellationToken);
        }

        //public async Task<Product?> GetByIdWithStockBatchesAsync(int id, CancellationToken cancellationToken)
        //{
        //    return await _context.Products
        //        .Include(p => p.StockBatches)
        //        .AsNoTracking()
        //        .Where(c => c.Id == id)
        //        .FirstOrDefaultAsync(cancellationToken);
        //}

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<StockBatch>> SearchAsync(string searchTerm, CancellationToken cancellationToken)
        {
            return await _context.StockBatches
                    .Include(p => p.Product)
                    .Where(sb => sb.Product.ProductName.Contains(searchTerm.ToLower()))
                    .ToListAsync(cancellationToken);

        }

        public async Task<(IEnumerable<Product> Items, int TotalCount)> StockBatchOverviewPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var query = _context.Products
                .Include(sb => sb.StockBatches)
                .AsNoTracking();

            var count = await query.CountAsync();

            var items = await query
                .OrderBy(sb => sb.ProductName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, count);

        }

        public async Task<(IEnumerable<StockBatch> Items, int TotalCount)> StockBatchPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var query = _context.StockBatches.AsNoTracking();
            var count = await query.CountAsync();

            var items = await query
                .OrderBy(sb => sb.DateReceived)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, count);
        }

        //FOR DASHBOARD PAGE
        public async Task<(int BatchCount, decimal UnitCount)> GetStockReceivedThisMonthAsync(CancellationToken cancellationToken)
        {
            var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);

            var batches = await _context.StockBatches
                .Where(sb => sb.DateReceived >= monthStart)
                .AsNoTracking()
                .ToListAsync();

            return (batches.Count, batches.Sum(b => b.QuantityReceived));
        }
    }
}
