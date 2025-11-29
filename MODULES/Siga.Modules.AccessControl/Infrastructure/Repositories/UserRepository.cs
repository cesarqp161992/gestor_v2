using Microsoft.EntityFrameworkCore;
using Siga.Modules.AccessControl.Domain.Entities;
using Siga.Modules.AccessControl.Infrastructure.Persistence;
using Siga.Shared.Kernel.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Siga.Modules.AccessControl.Infrastructure.Repositories;

public class UserRepository : IRepository<User>
{
    private readonly AccessControlDbContext _context;

    public UserRepository(AccessControlDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(object id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<IEnumerable<User>> ListAllAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task AddAsync(User entity)
    {
        await _context.Users.AddAsync(entity);
    }

    public void Update(User entity)
    {
        _context.Entry(entity).State = EntityState.Modified;
    }

    public void Delete(User entity)
    {
        _context.Users.Remove(entity);
    }
}
