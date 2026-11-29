using AgriOneInventorySystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Domain.Interfaces
{
    public interface IStockBatchesRepository
    {
        Task<IEnumerable<StockBatch>> GetAllAsync(CancellationToken cancellationToken);
        //Task<Product?> GetByIdWithStockBatchesAsync(int id, CancellationToken cancellationToken);
        void Add(StockBatch stockBatch);
        void Update(StockBatch stockBatch);

        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);
        Task<IEnumerable<StockBatch>> SearchAsync(string searchTerm, CancellationToken cancellationToken);
        Task<(IEnumerable<StockBatch> Items, int TotalCount)> StockBatchPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
        Task<(IEnumerable<Product> Items, int TotalCount)> StockBatchOverviewPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);

        Task<IEnumerable<StockBatch>> GetAvailableBatchesByProductAsync(int id, CancellationToken cancellationToken);

        Task<(int BatchCount, decimal UnitCount)> GetStockReceivedThisMonthAsync(CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }

}
