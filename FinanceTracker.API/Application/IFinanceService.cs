using FinanceTracker.API.Domain;

namespace FinanceTracker.API.Application
{
    public interface IFinanceService
    {
        Task<IEnumerable<Transaction>> GetAllAsync();
        Task<Transaction?> GetByIdAsync(int id);
        Task AddAsync(Transaction transaction);
        Task UpdateAsync(Transaction transaction);
        Task DeleteAsync(int id);
        Task<object> GetReportAsync();
    }
}
