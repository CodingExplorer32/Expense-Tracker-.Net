using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Services.UserService
{
    public interface ITokenService
    {
        Task<string> GenerateTokenAsync(ApplicationUser user);
        public string GenerateRefreshToken();

    }
}
