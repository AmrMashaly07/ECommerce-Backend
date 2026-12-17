using Application.Abstraction;
using Application.Abstraction.IRepositories;
using Application.Abstraction.Messaging;
using Domain.Entities.Customer;
using Domain.Entities.User;
using Domain.Shared;

namespace Application.Command.Registers;

internal class UserRegisterCommendHandler : ICommandHandler<UserRegisterCommend>
{
    private readonly ICustomerRepo _customerRepo;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepo _userRepo;

    public UserRegisterCommendHandler(IUserRepo userRepo, IUnitOfWork unitOfWork, IPasswordHasher passwordHasher, ICustomerRepo customerRepo    )
    {
        _userRepo = userRepo;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _customerRepo = customerRepo;
    }

    public async Task<Result> Handle(UserRegisterCommend request, CancellationToken cancellationToken)
    {
        var emailResult = Email.Create(request.Email);
        if (emailResult.IsFailure)
        {
            return Result.Failure(emailResult.Error?? Error.NullValue);
        }
        if (await _userRepo.IsEmailExistAsync(emailResult.Value!, cancellationToken) == true)
        {
            return Result.Failure(Error.EmailAlreadyExists);
        }
        var userId = Guid.NewGuid();
        string hashedPassword = _passwordHasher.Hash(request.Password);


        var user = User.Create(
            userId,
            emailResult.Value!,
            hashedPassword,
            request.firstName,
            request.lastName
            );
        var customer = Customer.Create(
            userId,
            emailResult.Value!,
            request.firstName,
            request.lastName
            );

        await _userRepo.AddUserAsync(user, cancellationToken)!;
        await _customerRepo.AddCustomerAsync(customer, cancellationToken)!;
        await _unitOfWork.CommitAsync(cancellationToken);
        return Result.Success();

    }
}
