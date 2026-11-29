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
    public class ExpensesRepository : IExpenseRepository
    {
        private readonly AgriOneInventorySystemDbContext _context;

        public ExpensesRepository(AgriOneInventorySystemDbContext context)
        {
            _context = context;
        }
        public void Add(Expense expense)
        {
            _context.Expenses.Add(expense);
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Expenses.AsNoTracking().AnyAsync(e => e.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<Expense>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Expenses.AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task<Expense?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Expenses.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        }

        public void Remove(Expense expense)
        {
            _context.Expenses.Remove(expense);

        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Expense>> SearchAsync(string searchTerm, CancellationToken cancellationToken)
        {
            return await _context.Expenses
                .Where(e => e.Category.ToLower().Contains(searchTerm.ToLower())
                        || e.Description.ToLower().Contains(searchTerm.ToLower()))
                .ToListAsync(cancellationToken);
        }

        public async Task<(IEnumerable<Expense> Items, int TotalCount)> ExpensesPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var query = _context.Expenses.AsNoTracking();
            var count = await query.CountAsync();

            var items = await query
                .OrderByDescending(e => e.Date)
                .ThenByDescending(e => e.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, count);

        }

        public void Update(Expense expense)
        {
            _context.Expenses.Update(expense);

        }
    }
}
