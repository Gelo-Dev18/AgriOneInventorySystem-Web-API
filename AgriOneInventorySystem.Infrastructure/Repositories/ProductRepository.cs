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
    public class ProductRepository : IProductRepository
    {
        private readonly AgriOneInventorySystemDbContext _context;

        public ProductRepository(AgriOneInventorySystemDbContext context)
        {
            _context = context;
        }

        public void Add(Product supplier)
        {
            _context.Products.Add(supplier);
        }

        public async Task<bool> ExistsAsync(int id, string product, CancellationToken cancellationToken)
        {
            return await _context.Products.AnyAsync(p => p.Id != id && p.ProductName == product, cancellationToken);
        }

        public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Products
                .Include(c => c.Category)
                .Include(s => s.Supplier)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Products
                .AsNoTracking()
                .Where(p => p.Id == id)
                .FirstOrDefaultAsync(cancellationToken);
        }


        public async Task<(IEnumerable<Product> Items, int TotalCount)> ProductPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .AsNoTracking();
            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                //.OrderBy(i => i.ProductName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public void Remove(Product product)
        {
            _context.Products.Remove(product);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Product>> SearchAsync(string searchTerm, CancellationToken cancellationToken)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(c => c.ProductName.ToLower().Contains(searchTerm.ToLower()))
                .ToListAsync(cancellationToken);
        }

        public void Update(Product product)
        {
            _context.Products.Update(product);
        }

        public async Task<bool> ProductExistAsync(string product, CancellationToken cancellationToken)
        {
            return await _context.Products
                .AsNoTracking()
                .AnyAsync(p => p.ProductName == product, cancellationToken);
        }

        public async Task<Product?> GetByIdWithStockBatchesAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Products
                .Include(p => p.StockBatches)
                .AsNoTracking()
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync(cancellationToken);
        }

    }
}
