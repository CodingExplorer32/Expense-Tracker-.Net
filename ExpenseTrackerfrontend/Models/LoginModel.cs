using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerfrontend.Models
{
    public class LoginModel
    {
        [Required]
        public  string? Email {  get; set; }
        [Required]
        [MinLength(6)]
        public  string? Password { get; set; }
    }
    public class LoginResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }

}
