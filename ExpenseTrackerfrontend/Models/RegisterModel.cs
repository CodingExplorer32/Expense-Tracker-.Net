using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerfrontend.Models
{
    public enum Gender 
    { 
        Male,Female,Others
    }

    public class RegisterModel
    {
        [Required]
        public string FirstName { get; set; } = "";
        [Required]
        public string LastName { get; set; } = null!;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
        [Required]
        [MinLength(6)]
        public string Password { get; set; } = null!;
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public DateTime DateofBirth { get; set; } = DateTime.Today;
        public Gender Gender { get; set; }
        //public string ProfileImageUrl { get; set; } = "string";

    }
}

