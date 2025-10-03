using FluentValidation;
using IPTMidtermexamcruz.DTO.ProductDTO;

namespace IPTMidtermexamcruz.Validators.ProductDTOValidator
{
    public class DeleteProductDTOValidator : AbstractValidator<DeleteProductDTO>
    {
        public DeleteProductDTOValidator()
        {
            RuleFor(p => p.ProductID)
                .GreaterThan(0).WithMessage("A valid ProductID (greater than zero) is required.");
        }
    }
}