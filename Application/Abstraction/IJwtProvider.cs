using Domain.Entities.User;

namespace Application.Abstraction;

public interface IJwtProvider
{
    string Generate(User user);

}
