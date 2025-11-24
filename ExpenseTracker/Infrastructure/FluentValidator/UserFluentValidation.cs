using ExpenseTracker.Domain.Entities;
using FluentValidation;

namespace ExpenseTracker.Infrastructure.FluentValidator
{
    internal sealed class UserFluentValidation : AbstractValidator<ApplicationUser>
    {
        public UserFluentValidation()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.PhoneNumber).NotEmpty().Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Invalid phone number format.");
        RuleFor(x => x.DateofBirth).LessThan(DateTime.Now).WithMessage("Date of birth must be in the past.");


        }
    }

}
