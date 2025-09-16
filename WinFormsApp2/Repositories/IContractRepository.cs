using WinFormsApp2.Models;

namespace WinFormsApp2.Repositories
{
    public interface IContractRepository : IRepository<Contract>
    {
        Task<IEnumerable<Contract>> GetContractsWithDetailsAsync();
        Task<IEnumerable<Contract>> GetUnclosedContractsAsync();
        Task<IEnumerable<Contract>> SearchContractsAsync(string searchTerm);
        Task<IEnumerable<Contract>> FilterContractsAsync(int? counterpartyId, bool? status, DateTime? beginDate, DateTime? endDate, string? country);
        Task CloseContractAsync(int contractId);
    }
}
