using Domain.Primitive;

namespace Domain.Events
{
    public record  UserRegisteredDomainEvent(Guid Id,Guid UserId ,string Email) : DomainEvent(Id)
    {
    }
}
