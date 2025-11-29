namespace Siga.Shared.Kernel.Interfaces;

public interface IUnitOfWork : IDisposable
{
    Task<int> CommitAsync();
}
