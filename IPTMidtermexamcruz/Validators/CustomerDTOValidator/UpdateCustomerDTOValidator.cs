using FluentValidation;
using IPTMidtermexamcruz.DTO.CustomerDTO;

namespace IPTMidtermexamcruz.Validators.CustomerDTOValidator
{
    public class UpdateCustomerDTOValidator : AbstractValidator<UpdateCustomerDTO>
    {
        public UpdateCustomerDTOValidator()
        {
            RuleFor(c => c.CustomerID)
                .GreaterThan(0).WithMessage("CustomerID must be greater than zero.");

            RuleFor(c => c.FirstName)
                .MinimumLength(1).MaximumLength(50)
                .WithMessage("First name should be 1 to 50 characters long.")
                .When(c => !string.IsNullOrWhiteSpace(c.FirstName));

            RuleFor(c => c.LastName)
                .MinimumLength(1).MaximumLength(50)
                .WithMessage("Last name should be 1 to 50 characters long.")
                .When(c => !string.IsNullOrWhiteSpace(c.LastName));

            RuleFor(c => c.ContactNumber)
                .Matches(@"^\+?[0-9]{7,15}$").WithMessage("Contact number must be 7–15 digits and may start with '+'.")
                .When(c => !string.IsNullOrWhiteSpace(c.ContactNumber));

            RuleFor(c => c.Email)
                .EmailAddress().WithMessage("Enter a valid email format (e.g., name@example.com).")
                .When(c => !string.IsNullOrWhiteSpace(c.Email));
        }
    }
}