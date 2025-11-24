using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Domain.Contracts
{
    public class ExpenseDto
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;
        public string Category { get; set; } = null!; 
    }
}
