namespace FinanceTracker.MVC.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
    public class Category
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    public class Transaction
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string? Description { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // Computed helpers for View
        public bool IsIncome => Amount > 0;
        public string AmountFormatted => $"{(Amount > 0 ? "+" : "")}{Amount:N2} ?";
    }

    public class FinanceReport
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal Balance => TotalIncome - TotalExpense;
        public List<Transaction> Transactions { get; set; } = new();
    }
}
