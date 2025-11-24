using ExpenseTracker.BlazorUI.Services;
using ExpenseTrackerfrontend.Components;
using ExpenseTrackerfrontend.Models;
using Microsoft.JSInterop;
using System;
using System.Text;
using System.Text.Json;

namespace ExpenseTrackerfrontend.Services
{
    public class AuthServicecs : IAuthService
    {
        private readonly IJSRuntime _runtime;
        private readonly HttpClient _httpClient;
        private readonly CustomAuthStateProvider _customAuthStateProvider;
        public AuthServicecs(IJSRuntime runtime,HttpClient httpClient, CustomAuthStateProvider customAuthStateProvider)
        {
            _httpClient = httpClient;
            _customAuthStateProvider = customAuthStateProvider;
            _runtime = runtime;
        }

        public async Task<bool> Login(LoginModel model)
        {
            var post = await _httpClient.PostAsJsonAsync("api/users/login", model);

            if (!post.IsSuccessStatusCode)
                return false;

            var content = await post.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<LoginResponse>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (string.IsNullOrEmpty(result?.AccessToken))
            {
                Console.WriteLine("Token Missing from response!");
                return false;
            }

            await _runtime.InvokeVoidAsync("localStorage.setItem", "authToken", result.AccessToken);
            await _runtime.InvokeVoidAsync("localStorage.setItem", "refreshToken", result.RefreshToken);

            await _customAuthStateProvider.MarkUserAsAuthenticated(result.AccessToken);
            return true;
        }


        public async Task Logout()
        {
           await _customAuthStateProvider.MarkUserAsLoggedOut();
            await _runtime.InvokeVoidAsync("localStorage.removeItem", "refreshToken");
        }

        public async Task<bool> Register(RegisterModel model)
        {
            try
            {
                var json = JsonSerializer.Serialize(model, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("api/users/register", content);

                var result = await response.Content.ReadAsStringAsync();
                Console.WriteLine("Register Response: " + result);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Register Exception: " + ex.Message);
                return false;
            }
        }



        public async Task<bool> RefreshToken()
        {
            var token = await _runtime.InvokeAsync<string>("localStorage.getItem", "authToken");
            var refreshToken = await _runtime.InvokeAsync<string>("localStorage.getItem", "refreshToken");

            if (string.IsNullOrEmpty(refreshToken))
                return false;

            var response = await _httpClient.PostAsJsonAsync("api/users/refresh-token",
                new RefreshTokenModel { AccessToken = token, RefreshToken = refreshToken });

            if (!response.IsSuccessStatusCode)
                return false;

            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (result == null)
                return false;

            await _runtime.InvokeVoidAsync("localStorage.setItem", "authToken", result.AccessToken);
            await _runtime.InvokeVoidAsync("localStorage.setItem", "refreshToken", result.RefreshToken);
            await _customAuthStateProvider.MarkUserAsAuthenticated(result.AccessToken);
            return true;
        }

    }
}


