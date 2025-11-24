using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseTracker.Domain.Entities
{
    public enum ExpenseCategory
    {
        Food,
        Transportation,
        Utilities,
        Entertainment,
        Healthcare,
        Education,
        Miscellaneous
    }

    public class Expense
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public DateTime Date { get; set; } = DateTime.Now;

        [Required]
        public ExpenseCategory Category { get; set; }

        public string? Description { get; set; }

        [Required]
        public string UserId { get; set; } = null!;

        public ApplicationUser? User { get; set; } 
    }
}
