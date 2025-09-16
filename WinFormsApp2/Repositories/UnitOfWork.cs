using WinFormsApp2.Data;
using WinFormsApp2.Models;

namespace WinFormsApp2.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ContractDbContext _context;
        private IContractRepository? _contracts;
        private IRepository<Counterparty>? _counterparties;
        private IRepository<Currency>? _currencies;

        public UnitOfWork(ContractDbContext context)
        {
            _context = context;
        }

        public IContractRepository Contracts
        {
            get
            {
                _contracts ??= new ContractRepository(_context);
                return _contracts;
            }
        }

        public IRepository<Counterparty> Counterparties
        {
            get
            {
                _counterparties ??= new Repository<Counterparty>(_context);
                return _counterparties;
            }
        }

        public IRepository<Currency> Currencies
        {
            get
            {
                _currencies ??= new Repository<Currency>(_context);
                return _currencies;
            }
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
