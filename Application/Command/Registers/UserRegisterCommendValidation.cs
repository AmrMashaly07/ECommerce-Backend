using FluentValidation;

namespace Application.Command.Registers;

public class UserRegisterCommendValidation : AbstractValidator<UserRegisterCommend>
{
    public UserRegisterCommendValidation()
    {
        RuleFor(x => x.Email).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Email is required")
            .MaximumLength(320).WithMessage("Email must not exceed 320 characters")
            .EmailAddress().WithMessage("Invalid email format");

        RuleFor(x => x.Password).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters long")
            .MaximumLength(100).WithMessage("Password must not exceed 100 characters")
            .NotEqual(x => x.Email).WithMessage("Password must be different from email");
        RuleFor(x => x.firstName).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("First name is required")
            .MaximumLength(50).WithMessage("First name must not exceed 50 characters");
        RuleFor(x => x.lastName).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Last name is required")
            .MaximumLength(50).WithMessage("Last name must not exceed 50 characters");
    }

}
