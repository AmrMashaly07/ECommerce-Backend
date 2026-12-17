using Domain.Primitive;

namespace Domain.Events;

public record OrderItemRemovedDomainEvent(Guid Id,Guid OrderId,Guid OrderItemId) : DomainEvent(Id);
