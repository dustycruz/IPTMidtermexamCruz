using FluentValidation;
using IPTMidtermexamcruz.DTO.TransactionDTO;

namespace IPTMidtermexamcruz.Validators.TransactionDTOValidator
{
    public class DeleteTransactionDTOValidator : AbstractValidator<DeleteTransactionDTO>
    {
        public DeleteTransactionDTOValidator()
        {
            RuleFor(t => t.TransactionID)
                .GreaterThan(0).WithMessage("A valid transaction ID (greater than 0) must be provided.");

            RuleFor(t => t.IsDeleted)
                .Equal(true).WithMessage("The IsDeleted flag must be set to true when deleting a transaction.");
        }
    }
}
