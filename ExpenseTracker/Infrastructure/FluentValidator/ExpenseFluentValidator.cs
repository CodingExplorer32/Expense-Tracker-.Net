using ExpenseTracker.Domain.Entities;
using FluentValidation;

namespace ExpenseTracker.Infrastructure.FluentValidator
{
    internal sealed class ExpenseFluentValidator:AbstractValidator<Expense>

    {
        public ExpenseFluentValidator()
        {
            RuleFor(e => e.Title).NotEmpty().WithMessage("Title is required.")
                                 .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");
            RuleFor(e => e.Amount).GreaterThan(0).WithMessage("Amount must be greater than O");
     
            RuleFor(e => e.Category).NotEmpty().IsInEnum().WithMessage("Invalid category.");
            RuleFor(e => e.Date).LessThanOrEqualTo(DateTime.Now).WithMessage("Date cannot be in the future.");
            RuleFor(e => e.Description).MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");
           

        }

    }
}
