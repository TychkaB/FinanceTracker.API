using Microsoft.EntityFrameworkCore;
using FinanceTracker.API.Infrastructure; // замініть на ваш namespace
using FinanceTracker.API.Domain; 
namespace FinanceTracker.API.Application
{
    

    public class FinanceService : IFinanceService
    {
        private readonly AppDbContext _context;
        public FinanceService(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Transaction>> GetAllAsync() =>
            await _context.Transactions.Include(t => t.Category).ToListAsync();

        public async Task<Transaction?> GetByIdAsync(int id) =>
            await _context.Transactions.FindAsync(id);

        public async Task AddAsync(Transaction transaction)
        {
            if (transaction == null) return; // Перевірка на null
            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
        }


        public async Task UpdateAsync(Transaction transaction)
        {
            _context.Transactions.Update(transaction);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var item = await _context.Transactions.FindAsync(id);
            if (item != null)
            {
                _context.Transactions.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<object> GetReportAsync()
        {
            var transactions = await _context.Transactions.Include(t => t.Category).ToListAsync();

            return new
            {
                TotalIncome = transactions.Where(t => t.Amount > 0).Sum(t => t.Amount),
                TotalExpense = Math.Abs(transactions.Where(t => t.Amount < 0).Sum(t => t.Amount)),
                Transactions = transactions.OrderByDescending(t => t.Date).ToList()
            };
        }
    }

}
