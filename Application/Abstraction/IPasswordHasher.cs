namespace Application.Abstraction;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string Password, string PasswordHash);
}
