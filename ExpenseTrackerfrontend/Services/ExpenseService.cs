using ExpenseTracker.BlazorUI.Services;
using ExpenseTrackerfrontend.Models;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ExpenseTrackerfrontend.Services
{
    public class ExpenseService : IExpense
    {
        private readonly HttpClient _httpClient;
        private readonly IJSRuntime _jsRuntime;
        private readonly CustomAuthStateProvider _authStateProvider;

        public ExpenseService(IJSRuntime jsRuntime, HttpClient httpClient, CustomAuthStateProvider authStateProvider)
        {
            _httpClient = httpClient;
            _jsRuntime = jsRuntime;
            _authStateProvider = authStateProvider;
        }

        private async Task AddJwtAsync()
        {
            var token = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "authToken");
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<IEnumerable<ExpenseModel>> GetAllExpensesAsync()
        {
            await AddJwtAsync();
            try
            {
                var response = await _httpClient.GetAsync("api/expenses");
                var json = await response.Content.ReadAsStringAsync();

                //Console.WriteLine($"HTTP Status: {response.StatusCode}");
                //Console.WriteLine($"Raw JSON: {json}");

                if (!response.IsSuccessStatusCode)
                    return Enumerable.Empty<ExpenseModel>();

                var result = JsonSerializer.Deserialize<List<ExpenseModel>>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) } // handles lowercase enum strings
                    }
                    );

                return result ?? Enumerable.Empty<ExpenseModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching books: {ex.Message}");
                return Enumerable.Empty<ExpenseModel>();
            }
        }

        public async Task<ExpenseModel> AddExpenseAsync(ExpenseModel expense)
        {
            await AddJwtAsync();
            var userId = await _authStateProvider.GetUserIdFromToken();
            if (userId == null) return new ExpenseModel();

            expense.UserId = userId;
            var response = await _httpClient.PostAsJsonAsync("api/expenses", expense);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ExpenseModel>() ?? new ExpenseModel();
        }

        public async Task<bool> UpdateExpenseAsync(int id, ExpenseModel expense)
        {
            await AddJwtAsync();
            var response = await _httpClient.PutAsJsonAsync($"api/expenses/{id}", expense);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteExpenseAsync(int Id)
        {
            await AddJwtAsync();
            var response = await _httpClient.DeleteAsync($"api/expenses/{Id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<ExpenseModel?> GetExpenseByIdAsync(int Id)
        {
            await AddJwtAsync();
            return await _httpClient.GetFromJsonAsync<ExpenseModel?>($"api/expenses/{Id}");
        }

        public async Task<decimal> GetTotalExpensesAsync()
        {
            await AddJwtAsync();
            return await _httpClient.GetFromJsonAsync<decimal>("api/expenses/total");
        }
        // In IExpense / ExpenseService
        public async Task<IEnumerable<ExpenseModel>> GetSearchExpense(string searchTerm)
        {
            await AddJwtAsync();
            var response = await _httpClient.GetFromJsonAsync<List<ExpenseModel>>($"api/expense/search?searchName={searchTerm}");
            return response ?? new List<ExpenseModel>(); // ensures it's never null
        }

    }
}
