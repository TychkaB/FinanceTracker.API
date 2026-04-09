using FinanceTracker.API.Application;
using Microsoft.AspNetCore.Mvc;
using FinanceTracker.API.Domain;


namespace FinanceTracker.API.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    public class FinanceController : ControllerBase
    {
        private readonly IFinanceService _service;
        public FinanceController(IFinanceService service) => _service = service;

        [HttpGet] // Отримати всі
        public async Task<IActionResult> Get() => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")] // Отримати один
        public async Task<IActionResult> GetById(int id) => Ok(await _service.GetByIdAsync(id));

        [HttpPost] // Створити
        public async Task<IActionResult> Post(Transaction transaction)
        {
            await _service.AddAsync(transaction);
            return Ok(transaction);
        }

        [HttpPut] // Оновити
        public async Task<IActionResult> Put(Transaction transaction)
        {
            await _service.UpdateAsync(transaction);
            return Ok();
        }

        [HttpDelete("{id}")] // Видалити
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("report")] // Звіт
        public async Task<IActionResult> GetReport() => Ok(await _service.GetReportAsync());
    }

}
