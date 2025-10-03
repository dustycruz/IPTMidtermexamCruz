using FluentValidation;
using IPTMidtermexamcruz.DTO.CustomerDTO;

namespace IPTMidtermexamcruz.Validators.CustomerDTOValidator
{
    public class CreateCustomerDTOValidator : AbstractValidator<CreateCustomerDTO>
    {
        public CreateCustomerDTOValidator()
        {
            RuleFor(c => c.FirstName)
                .NotEmpty().WithMessage("Please provide a first name.")
                .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.")
                .MinimumLength(1).WithMessage("First name must have at least 1 character.");

            RuleFor(c => c.LastName)
                .NotEmpty().WithMessage("Please provide a last name.")
                .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.")
                .MinimumLength(1).WithMessage("Last name must have at least 1 character.");

            RuleFor(c => c.ContactNumber)
                .NotEmpty().WithMessage("A contact number is required.")
                .Matches(@"^\+?[0-9]{7,15}$").WithMessage("Contact number format is not valid.")
                .MinimumLength(7).MaximumLength(15).WithMessage("Contact number must be between 7 and 15 digits.");

            RuleFor(c => c.Email)
                .NotEmpty().WithMessage("Email address is required.")
                .EmailAddress().WithMessage("Please enter a valid email address.");
        }
    }
}
