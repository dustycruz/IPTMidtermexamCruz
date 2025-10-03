using FluentValidation;
using IPTMidtermexamcruz.DTO.ProductDTO;

namespace IPTMidtermexamcruz.Validators.ProductDTOValidator
{
    public class CreateProductDTOValidator : AbstractValidator<CreateProductDTO>
    {
        public CreateProductDTOValidator()
        {
            RuleFor(p => p.ProductName)
                .NotEmpty().WithMessage("Please enter a product name.")
                .MinimumLength(1).MaximumLength(255)
                .WithMessage("Product name should be 1 to 255 characters long.");

            RuleFor(p => p.Price)
                .GreaterThan(0).WithMessage("Price must be a positive value.");

            RuleFor(p => p.StockQuantity)
                .GreaterThanOrEqualTo(0).WithMessage("Stock quantity cannot be less than zero.");
        }
    }
}