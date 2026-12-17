using Domain.Primitive;

namespace Domain.Events;

public record OrderCancelledDomainEvent(
    Guid OrderId,
    string? Reason = null
    ) : DomainEvent(Guid.NewGuid());

