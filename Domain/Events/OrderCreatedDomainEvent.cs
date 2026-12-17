using Domain.Primitive;

namespace Domain.Events;

public record OrderCreatedDomainEvent(Guid Id,Guid OrderId) : DomainEvent(Id);
