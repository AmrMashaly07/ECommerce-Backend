using Application.Abstraction;
using Application.Abstraction.IRepositories;
using Domain.Entities.User;
using Domain.Shared;
using Application.Abstraction.Messaging;
namespace Application.Command.Logins;

internal sealed class LoginCommendHander : ICommandHandler<LoginCommend, string>
{
    private readonly IJwtProvider _jwtProvider;
    private readonly IUserRepo _userRepo;
    private readonly IPasswordHasher _passwordHasher;
    public LoginCommendHander(IJwtProvider jwtProvider, IUserRepo userRepo, IPasswordHasher passwordHasher)
    {
        _jwtProvider = jwtProvider;
        _userRepo = userRepo;
        _passwordHasher = passwordHasher;
    }
    public async Task<Result<string>> Handle(LoginCommend request, CancellationToken cancellationToken)
    {
        Result<Email> emailResult = Email.Create(request.Email);
        if (emailResult.IsFailure)
        {
            return Result<string>.Failure(emailResult.Error ?? Error.NullValue);
        }

        User? user = await _userRepo.GetUserByEmailAsync(emailResult.Value!, cancellationToken);
        if (user == null)
        {
            return Result<string>.Failure(Error.NullValue);
        }
        var isPasswordValid = _passwordHasher.Verify(request.Password, user.PasswordHash!);
        if (!isPasswordValid)
        {
            return Result<string>.Failure(Error.InvalidValue);
        }
        string token = _jwtProvider.Generate(user);
        return Result<string>.Success(token);
    }


}

