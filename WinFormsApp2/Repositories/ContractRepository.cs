using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Models;

namespace WinFormsApp2.Repositories
{
    public class ContractRepository : Repository<Contract>, IContractRepository
    {
        public ContractRepository(DbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Contract>> GetContractsWithDetailsAsync()
        {
            return await _dbSet
                .Include(c => c.Counterparty)
                .Include(c => c.Currency)
                .ToListAsync();
        }

        public async Task<IEnumerable<Contract>> GetUnclosedContractsAsync()
        {
            return await _dbSet
                .Include(c => c.Counterparty)
                .Include(c => c.Currency)
                .Where(c => !c.Contract_Status)
                .ToListAsync();
        }

        public async Task<IEnumerable<Contract>> SearchContractsAsync(string searchTerm)
        {
            return await _dbSet
                .Include(c => c.Counterparty)
                .Include(c => c.Currency)
                .Where(c => c.Contract_No.Contains(searchTerm) || c.Contract_Name.Contains(searchTerm))
                .ToListAsync();
        }

        public async Task<IEnumerable<Contract>> FilterContractsAsync(int? counterpartyId, bool? status, DateTime? beginDate, DateTime? endDate, string? country)
        {
            var query = _dbSet
                .Include(c => c.Counterparty)
                .Include(c => c.Currency)
                .AsQueryable();

            if (counterpartyId.HasValue)
                query = query.Where(c => c.Id_Counterparty == counterpartyId.Value);

            if (status.HasValue)
                query = query.Where(c => c.Contract_Status == status.Value);

            if (beginDate.HasValue)
                query = query.Where(c => c.Contract_Begin_Date.Date >= beginDate.Value.Date);

            if (endDate.HasValue)
                query = query.Where(c => c.Contract_End_Date.Date <= endDate.Value.Date);

            if (!string.IsNullOrEmpty(country))
                query = query.Where(c => c.Counterparty.Counterparty_Country == country);

            return await query.ToListAsync();
        }

        public async Task CloseContractAsync(int contractId)
        {
            var contract = await GetByIdAsync(contractId);
            if (contract != null)
            {
                contract.Contract_Status = true;
                await UpdateAsync(contract);
            }
        }
    }
}
