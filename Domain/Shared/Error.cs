namespace Domain.Shared;

public sealed record Error(string Code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);
    public static readonly Error NullValue = new("NullValue", "The value cannot be null.");
    public static readonly Error InvalidValue = new("InvalidValue", "The value is invalid.");
    public static readonly Error EmailAlreadyExists = new("EmailAlreadyExists", "The email address is already in use.");    
    public static implicit operator Result(Error error) => Result.Failure(error);
}
