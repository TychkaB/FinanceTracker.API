using FinanceTracker.MVC.DAL;
using FinanceTracker.MVC.Models;

namespace FinanceTracker.MVC.BLL
{
    public interface IFinanceService
    {
        Task<List<Transaction>> GetAllTransactionsAsync();
        Task<Transaction?> GetTransactionByIdAsync(int id);
        Task<(bool Success, string Message)> AddTransactionAsync(Transaction transaction);
        Task<(bool Success, string Message)> UpdateTransactionAsync(Transaction transaction);
        Task<(bool Success, string Message)> DeleteTransactionAsync(int id);
        Task<FinanceReport> GetReportAsync();
        Task<List<Transaction>> FilterTransactionsAsync(string? type, string? category);
    }

    public class FinanceService : IFinanceService
    {
        private readonly IFinanceRepository _repository;

        public FinanceService(IFinanceRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Transaction>> GetAllTransactionsAsync()
        {
            var transactions = await _repository.GetAllAsync();
            return transactions.OrderByDescending(t => t.Date).ToList();
        }

        public async Task<Transaction?> GetTransactionByIdAsync(int id)
        {
            if (id <= 0) return null;
            return await _repository.GetByIdAsync(id);
        }

        public async Task<(bool Success, string Message)> AddTransactionAsync(Transaction transaction)
        {
            if (transaction.Amount == 0)
                return (false, "Сума не може бути нульовою.");

            if (transaction.Date == default)
                transaction.Date = DateTime.Now;

            var success = await _repository.CreateAsync(transaction);
            return success
                ? (true, "Транзакцію успішно додано.")
                : (false, "Помилка при додаванні транзакції.");
        }

        public async Task<(bool Success, string Message)> UpdateTransactionAsync(Transaction transaction)
        {
            if (transaction.Id <= 0)
                return (false, "Невірний ID транзакції.");

            if (transaction.Amount == 0)
                return (false, "Сума не може бути нульовою.");

            var success = await _repository.UpdateAsync(transaction);
            return success
                ? (true, "Транзакцію успішно оновлено.")
                : (false, "Помилка при оновленні транзакції.");
        }

        public async Task<(bool Success, string Message)> DeleteTransactionAsync(int id)
        {
            if (id <= 0)
                return (false, "Невірний ID транзакції.");

            var success = await _repository.DeleteAsync(id);
            return success
                ? (true, "Транзакцію успішно видалено.")
                : (false, "Помилка при видаленні транзакції.");
        }

        public async Task<FinanceReport> GetReportAsync()
        {
            // Try getting report from API first
            var report = await _repository.GetReportAsync();
            if (report != null) return report;

            // Fallback: calculate from transactions
            var transactions = await _repository.GetAllAsync();
            return new FinanceReport
            {
                TotalIncome = transactions.Where(t => t.Amount > 0).Sum(t => t.Amount),
                TotalExpense = Math.Abs(transactions.Where(t => t.Amount < 0).Sum(t => t.Amount)),
                Transactions = transactions.OrderByDescending(t => t.Date).ToList()
            };
        }

        public async Task<List<Transaction>> FilterTransactionsAsync(string? type, string? category)
        {
            var all = await _repository.GetAllAsync();

            if (type == "income")
                all = all.Where(t => t.Amount > 0).ToList();
            else if (type == "expense")
                all = all.Where(t => t.Amount < 0).ToList();

            if (!string.IsNullOrWhiteSpace(category))
                all = all.Where(t => t.Category?.Name?.Contains(category, StringComparison.OrdinalIgnoreCase) == true).ToList();

            return all.OrderByDescending(t => t.Date).ToList();
        }
    }
}