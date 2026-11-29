using AgriOneInventorySystem.Application.Common.Models;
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
    public class SupplierRepository : ISupplierRepository
    {
        private readonly AgriOneInventorySystemDbContext _context;

        public SupplierRepository(AgriOneInventorySystemDbContext context)
        {
            _context = context;
        }

        public void Add(Supplier supplier)
        {
            _context.Suppliers.Add(supplier);

        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Suppliers.AnyAsync(s => s.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<Supplier>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Suppliers.ToListAsync(cancellationToken);
        }

        public async Task<Supplier?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Suppliers.FindAsync(id, cancellationToken);
        }

        public void Remove(Supplier supplier)
        {
            _context.Suppliers.Remove(supplier);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        public void Update(Supplier supplier)
        {
            _context.Suppliers.Update(supplier);
        }

        public async Task<IEnumerable<Supplier>> SearchAsync(string searchTerm, CancellationToken cancellationToken)
        {
            return await _context.Suppliers
                    .Where(s => s.Name.ToLower().Contains(searchTerm.ToLower())
                            || s.CompanyName.ToLower().Contains(searchTerm.ToLower())
                            || s.Address.ToLower().Contains(searchTerm.ToLower())
                            || s.Contact.ToLower().Contains(searchTerm.ToLower())
                            || s.Email.ToLower().Contains(searchTerm.ToLower()))
                    .ToListAsync(cancellationToken);
        }

        public async Task<(IEnumerable<Supplier> Items, int TotalCount)> SupplierPaginationAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var query = _context.Suppliers.AsNoTracking();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(i => i.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

    }
}
