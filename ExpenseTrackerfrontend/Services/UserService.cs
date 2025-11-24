using Microsoft.JSInterop;
using System.Net.Http.Headers;

namespace ExpenseTrackerfrontend.Services
{
    public interface IUserService
    {
        Task<object?> GetCurrentUser();
    }
    public class UserService 
    {
        private readonly IJSRuntime _runtime;
        private readonly HttpClient _httpClient;
        public UserService(IJSRuntime runtime, HttpClient httpClient)
        {
            _runtime = runtime;
            _httpClient = httpClient;

        }
        public async Task<object?> GetCurrentUser()
        {
            var token = await _runtime.InvokeAsync<string>("localstorage.getItem", "authToken");
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            var currentUser = await _httpClient.GetAsync("api/users/current");
            if (currentUser.IsSuccessStatusCode)
                return await currentUser.Content.ReadFromJsonAsync<object>();

            return null;
        }
    }

}
