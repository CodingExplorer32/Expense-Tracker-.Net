using ExpenseTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata;

namespace ExpenseTracker.Domain.Constracts
{
    public class UserRegisterDto
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public required string ConfirmPassword { get; set; }
        public string FullName => $"{FirstName} {LastName}";

        public DateTime DateofBirth { get; set; }
        public string? ProfileImageUrl { get; set; }
        public Gender   Gender { get; set; }

    }
    public class UserRegisterResponseDto 
    {
        public  required string Message { get; set; }

}
    public class UserResponseDto 
    {
        public string? RefreshToken { get; set; }
        public string? AccessToken { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public required string Id { get; set; }


    }

    public class UserLoginDto 
    {   
        public required string Email { get; set; }
        public required string Password { get; set; }

    }
    public class CurrentUserResponseDto 
    { 
      public string? AccessToken { get; set; } = string.Empty;
      public DateTime CreatedAt { get; set; }
      public DateTime UpdatedAt { get; set; }
    }
    public class UpdateUserDto
    {
        public string ?FirstName { get; set; }
        public string ?LastName { get; set; }
        public DateTime DateofBirth { get; set; }
        public string? ProfileImageUrl { get; set; }
    }
    public class RevokeRefreshTokenResponse
    {
        public required string Message {get;set;}
    }
    public class RefreshTokenRequestDto
    {
        public required string RefreshToken { get; set; }
    }





}
