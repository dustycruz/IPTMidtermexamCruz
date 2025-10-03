using FluentValidation;
using IPTMidtermexamcruz.DTO.CustomerDTO;

namespace IPTMidtermexamcruz.Validators.CustomerDTOValidator
{
    public class DeleteCustomerDTOValidator : AbstractValidator<DeleteCustomerDTO>
    {
        public DeleteCustomerDTOValidator()
        {
            RuleFor(c => c.CustomerID)
                .GreaterThan(0).WithMessage("A valid CustomerID (greater than 0) must be supplied.");
        }
    }
}