using FluentValidation;
using IPTMidtermexamcruz.DTO.ProductDTO;

namespace IPTMidtermexamcruz.Validators.ProductDTOValidator
{
    public class UpdateProductDTOValidator : AbstractValidator<UpdateProductDTO>
    {
        public UpdateProductDTOValidator()
        {
            RuleFor(p => p.ProductID)
                .GreaterThan(0).WithMessage("ProductID must be greater than zero.");

            RuleFor(p => p.ProductName)
                .MinimumLength(1).MaximumLength(255)
                .WithMessage("Product name length must be between 1 and 255 characters.")
                .When(p => !string.IsNullOrWhiteSpace(p.ProductName));

            RuleFor(p => p.Price)
                .GreaterThan(0).WithMessage("Price must be greater than zero.")
                .When(p => p.Price != default);

            RuleFor(p => p.StockQuantity)
                .GreaterThanOrEqualTo(0).WithMessage("Stock quantity must be zero or higher.")
                .When(p => p.StockQuantity >= 0);
        }
    }
}
