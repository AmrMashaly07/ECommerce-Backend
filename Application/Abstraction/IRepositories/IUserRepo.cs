using Domain.Entities.User;

namespace Application.Abstraction.IRepositories;

public interface IUserRepo
{
    Task<bool?> IsEmailExistAsync(Email email, CancellationToken cancellationToken);
    Task? AddUserAsync(User user, CancellationToken cancellationToken);
    Task<User?> GetUserByEmailAsync(Email email, CancellationToken cancellationToken);
    Task<User?> GetUserByIdAsync(Guid id, CancellationToken cancellationToken);
    Task? UpdateUserAsync(User user, CancellationToken cancellationToken);
    Task? RemoveUserAsync(Guid id, CancellationToken cancellationToken);

}
