using AgriOneInventorySystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Domain.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken);
        Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Product?> GetByIdWithStockBatchesAsync(int id, CancellationToken cancellationToken);
        Task<bool> ProductExistAsync(string product, CancellationToken cancellationToken);
        void Add(Product product);
        void Update(Product product);
        void Remove(Product product);
        Task<bool> ExistsAsync(int id, string product, CancellationToken cancellationToken);
        Task<IEnumerable<Product>> SearchAsync(string searchTerm, CancellationToken cancellationToken);
        Task<(IEnumerable<Product> Items, int TotalCount)> ProductPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
