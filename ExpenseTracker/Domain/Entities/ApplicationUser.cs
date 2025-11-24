using Microsoft.AspNetCore.Identity;

namespace ExpenseTracker.Domain.Entities
{
    public enum Gender
    {
        Male, Female, Others
    }

    public class ApplicationUser : IdentityUser
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string FullName { get; set; }
        public Gender Gender { get; set; }
        public DateTime DateofBirth { get; set; }
     
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
       
       
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
      
    }
}






