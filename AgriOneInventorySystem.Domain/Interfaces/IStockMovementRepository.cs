using AgriOneInventorySystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Domain.Interfaces
{
    public interface IStockMovementRepository
    {
        Task SaveChangesAsync(CancellationToken cancellationToken);
        Task<(IEnumerable<StockMovement> Items, int TotalCount)> StockMovementPaginationAsync(int pageNumber, int pageSize, string? type, CancellationToken cancellationToken);
        Task<(IEnumerable<StockMovement> Items, int TotalCount)> StockMovementByProductPaginationAsync(int ProductId, int pageNumber, int pageSize, CancellationToken cancellationToken);

        void Add(StockMovement stockMovement);
    }
}
