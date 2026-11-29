using AgriOneInventorySystem.Application.Features.Categories.Queries.GetCategories;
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
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AgriOneInventorySystemDbContext _context;

        public CategoryRepository(AgriOneInventorySystemDbContext context)
        {
            _context = context; 
        }

        public void Add(Category category)
        {
            _context.Categories.Add(category);
        }

        public async Task<bool> ExistsAsync(int id, string category, CancellationToken cancellationToken)
        {
            return await _context.Categories
                .AsNoTracking()
                .AnyAsync(c => c.Name == category && c.Id != id, cancellationToken);
        }
        public async Task<bool> CategoryExistAsync(string category, CancellationToken cancellationToken)
        {

            return await _context.Categories
                .AsNoTracking()
                .AnyAsync(c => c.Name == category, cancellationToken);

        }
        public async Task<IEnumerable<Category>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Categories
                            .AsNoTracking()
                            .OrderBy(c => c.Name)
                            .ToListAsync(cancellationToken);
        }

        public async Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Categories
                .AsNoTracking()
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public void Remove(Category category)
        {
            _context.Categories.Remove(category);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        public void Update(Category category)
        {
            _context.Categories.Update(category);
        }

        public async Task<IEnumerable<Category>> SearchAsync(string searchTerm, CancellationToken cancellationToken)
        {

            return await _context.Categories
                .Where(c => c.Name.ToLower().Contains(searchTerm.ToLower())
                         || c.Description.ToLower().Contains(searchTerm.ToLower()))
                .ToListAsync(cancellationToken);
        }

        public async Task<(IEnumerable<Category> Items, int TotalCount)> CategoryPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var query = _context.Categories.AsNoTracking();
            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(i => i.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }


    }
}
