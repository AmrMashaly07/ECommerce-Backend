using Domain.Entities.User;
using Domain.Primitive;

namespace Domain.Entities.Customer;

public class Customer : AggregateRoot
{
    private Customer( Guid userId, Email email, string? firstName, string? lastName)
    {
        UserId = userId;
        Email = email;
        FirstName = firstName;
        LastName = lastName;
    }
    private Customer() { }
    public Guid UserId { get; private set; }
    public Email? Email { get; private set; } 
    public string? FirstName { get; private set; } = string.Empty;
    public string? LastName { get; private set; } = string.Empty;

    public static Customer Create( Guid userId, Email email, string? firstName, string? lastName)
    {
        var customer = new Customer( userId, email, firstName, lastName);
        return customer;
    }


}
