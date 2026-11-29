using AgriOneInventorySystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Domain.Interfaces
{
    public interface ISupplierRepository
    {
        Task<IEnumerable<Supplier>> GetAllAsync(CancellationToken cancellationToken);
        Task<Supplier?> GetByIdAsync(int id, CancellationToken cancellationToken);
        void Add(Supplier supplier);
        void Update(Supplier supplier);
        void Remove(Supplier supplier);
        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);
        Task<IEnumerable<Supplier>> SearchAsync(string searchTerm, CancellationToken cancellationToken);
        Task<(IEnumerable<Supplier> Items, int TotalCount)> SupplierPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
