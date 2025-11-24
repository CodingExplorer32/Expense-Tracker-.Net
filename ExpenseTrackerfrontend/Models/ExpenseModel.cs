using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ExpenseTrackerfrontend.Models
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


    public class ExpenseModel
    {
        public string UserId { get; set; } = default!;
        public int Id { get; set; }
        [Required]
        [StringLength(10)]
        public string Title { get; set; } = null!;
        [Required]
        
        public decimal Amount { get; set; }
        [Required]
        [MinLength(10)]
        public string Description { get; set; } = string.Empty;
        [Required]
        public DateTime Date { get; set; } = DateTime.Now;
        [Required]
        [JsonConverter(typeof(JsonStringEnumConverter))]

        public ExpenseCategory Category { get; set; }
    }
}
