using FluentValidation;
using IPTMidtermexamcruz.DTO.TransactionDTO;

namespace IPTMidtermexamcruz.Validators.TransactionDTOValidator
{
    public class UpdateTransactionDTOValidator : AbstractValidator<UpdateTransactionDTO>
    {
        public UpdateTransactionDTOValidator()
        {
            RuleFor(t => t.TransactionID)
                .GreaterThan(0).WithMessage("Transaction ID should be greater than zero.");

            RuleFor(t => t.TotalAmount)
                .GreaterThan(0).WithMessage("Total amount has to be more than zero.")
                .When(t => t.TotalAmount > 0);

            RuleFor(t => t.AmountPaid)
                .GreaterThan(0).WithMessage("Amount paid must be more than zero.")
                .When(t => t.AmountPaid > 0);

            RuleFor(t => t.ChangeGiven)
                .GreaterThanOrEqualTo(0).WithMessage("Change given must be zero or higher.")
                .When(t => t.ChangeGiven >= 0);

            RuleFor(t => t.PaymentMethod)
                .NotEmpty().WithMessage("Please provide a payment method.")
                .MaximumLength(50).WithMessage("Payment method cannot exceed 50 characters.")
                .When(t => !string.IsNullOrWhiteSpace(t.PaymentMethod));
        }
    }
}