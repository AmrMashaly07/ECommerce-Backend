using Application.Abstraction;
using Domain.Entities.User;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Services;

public class PasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<User> _passwordHasher = new();
    public string Hash(string password)
    {
        return _passwordHasher.HashPassword(null!, password);
    }

    public bool Verify(string Password, string PasswordHash)
    {
       var result = _passwordHasher.VerifyHashedPassword(null!, PasswordHash, Password);
       return result!= PasswordVerificationResult.Failed;
    }
}
