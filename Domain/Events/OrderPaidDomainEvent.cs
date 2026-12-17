using Domain.Primitive;

namespace Domain.Events;

public sealed record OrderPaidDomainEvent(
    Guid OrderId,
    string PaymentNumber,
    decimal PaidAmount
    ) : DomainEvent(Guid.NewGuid());

