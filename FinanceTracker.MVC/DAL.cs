using System.Text;
using System.Text.Json;
using FinanceTracker.MVC.Models;

namespace FinanceTracker.MVC.DAL
{
    public interface IFinanceRepository
    {
        Task<List<Transaction>> GetAllAsync();
        Task<Transaction?> GetByIdAsync(int id);
        Task<bool> CreateAsync(Transaction transaction);
        Task<bool> UpdateAsync(Transaction transaction);
        Task<bool> DeleteAsync(int id);
        Task<FinanceReport?> GetReportAsync();
    }

    public class FinanceRepository : IFinanceRepository
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public FinanceRepository(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<List<Transaction>> GetAllAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/Finance");
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Transaction>>(json, _jsonOptions) ?? new List<Transaction>();
            }
            catch
            {
                return new List<Transaction>();
            }
        }

        public async Task<Transaction?> GetByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/Finance/{id}");
                if (!response.IsSuccessStatusCode) return null;
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Transaction>(json, _jsonOptions);
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> CreateAsync(Transaction transaction)
        {
            var json = JsonSerializer.Serialize(transaction);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Відправляємо запит до API
            var response = await _httpClient.PostAsync("/api/Finance", content);

            // Якщо API відповіло помилкою (наприклад, статус 400 або 500)
            if (!response.IsSuccessStatusCode)
            {
                // Читаємо, що саме пішло не так на стороні сервера
                var errorDetails = await response.Content.ReadAsStringAsync();

                // Штучно викликаємо помилку, щоб ви побачили її на екрані
                throw new Exception($"Помилка API! Статус: {response.StatusCode}. Деталі: {errorDetails}");
            }

            return true;
        }

        public async Task<bool> UpdateAsync(Transaction transaction)
        {
            try
            {
                var json = JsonSerializer.Serialize(transaction);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync("/api/Finance", content);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/Finance/{id}");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<FinanceReport?> GetReportAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/Finance/report");
                if (!response.IsSuccessStatusCode) return null;
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<FinanceReport>(json, _jsonOptions);
            }
            catch
            {
                return null;
            }
        }
    }
}