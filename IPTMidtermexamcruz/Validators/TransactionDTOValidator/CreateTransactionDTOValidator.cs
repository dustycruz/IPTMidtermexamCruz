using FluentValidation;
using IPTMidtermexamcruz.DTO.TransactionDTO;

namespace IPTMidtermexamcruz.Validators.TransactionDTOValidator
{
    public class CreateTransactionDTOValidator : AbstractValidator<CreateTransactionDTO>
    {
        public CreateTransactionDTOValidator()
        {
            RuleFor(t => t.TotalAmount)
                .GreaterThan(0).WithMessage("Total amount must be a positive value.");

            RuleFor(t => t.AmountPaid)
                .GreaterThan(0).WithMessage("Amount paid should be more than zero.");

            RuleFor(t => t.ChangeGiven)
                .GreaterThanOrEqualTo(0).WithMessage("Change given cannot be negative.");

            RuleFor(t => t.PaymentMethod)
                .NotEmpty().WithMessage("A payment method is required.")
                .MaximumLength(50).WithMessage("Payment method should not exceed 50 characters.");
        }
    }
}
