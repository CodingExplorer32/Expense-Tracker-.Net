using System.Security.Claims;

namespace ExpenseTracker.Repository
{
    public class CurrentUser : ICurrentUser
    {
        private readonly    IHttpContextAccessor _httpContextAccessor;

        public CurrentUser( IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public  string GetUserId()
        {
            
         string? userId =  _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
         return userId ?? string.Empty;
        }
    }
}
