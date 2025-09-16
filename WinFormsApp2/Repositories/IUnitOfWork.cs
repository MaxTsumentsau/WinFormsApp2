using WinFormsApp2.Models;

namespace WinFormsApp2.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IContractRepository Contracts { get; }
        IRepository<Counterparty> Counterparties { get; }
        IRepository<Currency> Currencies { get; }
        Task<int> SaveChangesAsync();
    }
}
