using Domain.Events;
using Domain.Primitive;
namespace Domain.Entities.User;

public class User : AggregateRoot
{
    private User(Guid id ,Email email ,string? passwordHash,string? firstName,string? lastName) 
    {
        Id = id;
        Email = email;
        PasswordHash = passwordHash;
        FirstName = firstName;
        LastName = lastName;
    }
    private User() { }
    
    public Email? Email { get; private set; } 
    public string? PasswordHash { get; private set; } = string.Empty;
    public string? FirstName { get; private set; } = string.Empty;
    public string? LastName { get; private set; } = string.Empty;

    public DateTime DateTimeCreated { get; private set; } = DateTime.UtcNow;

    public static User Create(Guid id, Email email, string? passwordHash, string? firstName, string? lastName)
    {
        var user = new User(id, email, passwordHash, firstName, lastName);
        
        user.AddDomainEvent(new UserRegisteredDomainEvent(Guid.NewGuid(), id, email.Value));
        return user;
    }


}
