using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.User
{
    public record Email(string Value)
    {
        public const int MaxLength = 100;
        public static Result<Email> Create(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return Result<Email>.Failure(new("Email.Empty", "Email cannot be empty."));
            }
            if (email.Length > MaxLength)
            {
                return Result<Email>.Failure(new("Email.TooLong", $"Email cannot be longer than {MaxLength} characters."));
            }

            return Result<Email>.Success(new Email(email));
        }

    }
}
