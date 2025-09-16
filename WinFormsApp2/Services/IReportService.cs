using WinFormsApp2.Models;

namespace WinFormsApp2.Services
{
    public interface IReportService
    {
        Task<byte[]> GeneratePdfReportAsync(IEnumerable<Contract> contracts, DateTime reportDate);
        Task<byte[]> GenerateWordReportAsync(IEnumerable<Contract> contracts, DateTime reportDate);
    }
}
