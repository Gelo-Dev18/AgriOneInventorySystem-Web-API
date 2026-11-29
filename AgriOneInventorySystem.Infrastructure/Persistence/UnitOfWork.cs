using AgriOneInventorySystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AgriOneInventorySystemDbContext _context;
        private IDbContextTransaction? _transaction;
        public UnitOfWork(AgriOneInventorySystemDbContext context)
        {
            _context = context;
        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken)
        {
            _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken)
        {
            await _transaction!.CommitAsync(cancellationToken);
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken)
        {
            await _transaction!.RollbackAsync(cancellationToken);
        }
        //public async Task SaveChangeAsync(CancellationToken cancellationToken)
        //{
        //    await _context.SaveChangesAsync(cancellationToken);
        //}
    }
}
