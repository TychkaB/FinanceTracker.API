using System.ComponentModel.DataAnnotations;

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

        [Required(ErrorMessage = "Вкажіть суму транзакції")]
        [Range(0.01, 1000000, ErrorMessage = "Сума має бути більше 0")]
        [Display(Name = "Сума")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Вкажіть дату")]
        [Display(Name = "Дата")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Опис є обов'язковим")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Опис має містити від 3 до 100 символів")]
        [Display(Name = "Опис")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Оберіть категорію")]
        [Display(Name = "Категорія")]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        public bool IsIncome => Amount > 0;
        public string AmountFormatted => $"{(Amount > 0 ? "+" : "")}{Amount:N2} ₴";
    }

    public class FinanceReport
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal Balance => TotalIncome - TotalExpense;
        public List<Transaction> Transactions { get; set; } = new();
    }
}
