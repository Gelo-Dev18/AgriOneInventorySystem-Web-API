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
    public class RegisterRepository : IRegisterRepository
    {
        private readonly AgriOneInventorySystemDbContext _agriOneInventorySystemDbContext;

        public RegisterRepository(AgriOneInventorySystemDbContext agriOneInventorySystemDbContext)
        {
            _agriOneInventorySystemDbContext = agriOneInventorySystemDbContext;
        }

        public void Add(User user)
        {
            _agriOneInventorySystemDbContext.Users.Add(user);
        }

        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _agriOneInventorySystemDbContext.Users.AnyAsync(u => u.Id == id, cancellationToken);
        }

        public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
        {
            return await _agriOneInventorySystemDbContext.Users.FirstOrDefaultAsync(u => u.Username == username, cancellationToken);
        }

        public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _agriOneInventorySystemDbContext.Users.FindAsync(id, cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _agriOneInventorySystemDbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
