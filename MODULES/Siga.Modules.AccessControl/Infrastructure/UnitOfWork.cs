using Siga.Modules.AccessControl.Infrastructure.Persistence;
using Siga.Shared.Kernel.Interfaces;
using System.Threading.Tasks;

namespace Siga.Modules.AccessControl.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly AccessControlDbContext _context;

    public UnitOfWork(AccessControlDbContext context)
    {
        _context = context;
    }

    public Task<int> CommitAsync()
    {
        return _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
