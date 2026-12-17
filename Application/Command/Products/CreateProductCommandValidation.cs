using FluentValidation;

namespace Application.Command.Products;

public class CreateProductCommandValidation : AbstractValidator<CreateNewProductCommand>
{
    public CreateProductCommandValidation()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required");
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than 0");
    }



}
