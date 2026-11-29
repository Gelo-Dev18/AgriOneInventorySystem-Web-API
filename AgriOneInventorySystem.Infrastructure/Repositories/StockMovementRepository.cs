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
    public class StockMovementRepository : IStockMovementRepository
    {
        private readonly AgriOneInventorySystemDbContext _context;
        public StockMovementRepository(AgriOneInventorySystemDbContext context)
        {
            _context = context;
        }

        public void Add(StockMovement stockMovement)
        {
            _context.StockMovements.Add(stockMovement);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<(IEnumerable<StockMovement> Items, int TotalCount)> StockMovementByProductPaginationAsync(int productId, int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var query = _context.StockMovements
                .Include(sm => sm.Product)
                .Include(sm => sm.StockBatch)
                .Where(sm => sm.ProductId == productId)
                .AsNoTracking();

            var count = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(x => x.Date)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, count);

        }

        public async Task<(IEnumerable<StockMovement> Items, int TotalCount)> StockMovementPaginationAsync(
            int pageNumber, int pageSize, string? type, CancellationToken cancellationToken)
        {
            var query = _context.StockMovements
                .Include(sm => sm.Product)
                .Include(sm => sm.StockBatch)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(type))
                query = query.Where(sm => sm.Type == type);

            var count = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(x => x.Date)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, count);
        }
    }
}
