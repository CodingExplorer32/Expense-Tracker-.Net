using ExpenseTrackerfrontend.Models;

namespace ExpenseTrackerfrontend.Services
{
    public interface IAuthService
    {
        Task<bool> Register(RegisterModel model);
        Task<bool>Login(LoginModel model);
        Task Logout();
        Task<bool> RefreshToken();
        
    }
}
