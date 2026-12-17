using Domain.Primitive;
using Infrastructure.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Text.Json;

namespace Infrastructure.Persistence.Interceptors;

public sealed class ConvertDomainEventToOutbuxInterceptors : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        DbContext? context = eventData.Context;
        if (context == null) return base.SavingChangesAsync(eventData, result, cancellationToken);
              var outboxMessages = context.ChangeTracker.Entries<AggregateRoot>()
            .Select(x => x.Entity)
            .SelectMany(AggregateRoot =>
            {
                var domainEvents = AggregateRoot.GetDomainEvents();
                AggregateRoot.ClearDomainEvents();
                return domainEvents;
            })
            .Select(
            domainEvent => new OutboxMessage
            {
                OccurredOnUtc = DateTime.UtcNow,
                Type = domainEvent.GetType().FullName ?? string.Empty,
                Content = JsonSerializer.Serialize(domainEvent, domainEvent.GetType())
            })
            .ToList();
        context.Set<OutboxMessage>().AddRange(outboxMessages);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

}
