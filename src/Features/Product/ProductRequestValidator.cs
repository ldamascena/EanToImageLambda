using EanToImageLambda.Features.Product;
using FluentValidation;

public class ProductRequestValidator : AbstractValidator<ProductRequest>
{
    public ProductRequestValidator()
    {
        RuleFor(x => x.Ean)
            .NotEmpty().WithMessage("EAN é obrigatório")
            .Length(8, 14).WithMessage("EAN deve ter entre 8 e 14 dígitos")
            .Matches(@"^\d+$").WithMessage("EAN deve conter apenas números");
    }
}
