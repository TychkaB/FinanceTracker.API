using FinanceTracker.MVC.BLL;
using FinanceTracker.MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker.MVC.Controllers
{
    public class FinanceController : Controller
    {
        private readonly IFinanceService _financeService;

        public FinanceController(IFinanceService financeService)
        {
            _financeService = financeService;
        }

        // GET: /Finance — список транзакцій
        public async Task<IActionResult> Index(string? type, string? category)
        {
            List<Transaction> transactions;

            if (!string.IsNullOrEmpty(type) || !string.IsNullOrEmpty(category))
                transactions = await _financeService.FilterTransactionsAsync(type, category);
            else
                transactions = await _financeService.GetAllTransactionsAsync();

            ViewBag.FilterType = type;
            ViewBag.FilterCategory = category;
            return View(transactions);
        }

        // GET: /Finance/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var transaction = await _financeService.GetTransactionByIdAsync(id);
            if (transaction == null) return NotFound();
            return View(transaction);
        }

        // GET: /Finance/Create
        public IActionResult Create()
        {
            return View(new Transaction { Date = DateTime.Now });
        }

        // POST: /Finance/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Transaction transaction)
        {
            if (!ModelState.IsValid) return View(transaction);

            var (success, message) = await _financeService.AddTransactionAsync(transaction);
            if (success)
            {
                TempData["Success"] = message;
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", message);
            return View(transaction);
        }

        // GET: /Finance/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var transaction = await _financeService.GetTransactionByIdAsync(id);
            if (transaction == null) return NotFound();
            return View(transaction);
        }

        // POST: /Finance/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Transaction transaction)
        {
            if (!ModelState.IsValid) return View(transaction);

            var (success, message) = await _financeService.UpdateTransactionAsync(transaction);
            if (success)
            {
                TempData["Success"] = message;
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", message);
            return View(transaction);
        }

        // POST: /Finance/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var (success, message) = await _financeService.DeleteTransactionAsync(id);
            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Index));
        }

        // GET: /Finance/Report
        public async Task<IActionResult> Report()
        {
            var report = await _financeService.GetReportAsync();
            return View(report);
        }
    }
}