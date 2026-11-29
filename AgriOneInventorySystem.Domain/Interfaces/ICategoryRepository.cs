using AgriOneInventorySystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Domain.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync(CancellationToken cancellationToken);
        Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken);
        void Add(Category category);
        void Update(Category category);
        void Remove(Category category);
        Task<bool> ExistsAsync(int id, string category, CancellationToken cancellationToken);
        Task<bool> CategoryExistAsync(string category, CancellationToken cancellationToken);
        Task<IEnumerable<Category>> SearchAsync(string searchTerm, CancellationToken cancellationToken);
        Task<(IEnumerable<Category> Items, int TotalCount)> CategoryPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
