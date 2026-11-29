using AgriOneInventorySystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Domain.Interfaces
{
    public interface IExpenseRepository
    {
        Task<IEnumerable<Expense>> GetAllAsync(CancellationToken cancellationToken);
        Task<Expense?> GetByIdAsync(int id, CancellationToken cancellationToken);
        void Add(Expense expense);
        void Update(Expense expense);
        void Remove(Expense expense);
        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);
        Task<IEnumerable<Expense>> SearchAsync(string searchTerm, CancellationToken cancellationToken);
        Task<(IEnumerable<Expense> Items, int TotalCount)> ExpensesPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
