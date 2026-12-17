using Domain.Primitive;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Outbox;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Quartz;
using System.Text.Json;

namespace Infrastructure.BackgroundJobs
{
    public class ProcessOutboxMessagesJob : IJob
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IPublisher _publisher;

        public ProcessOutboxMessagesJob(ApplicationDbContext dbContext, IPublisher publisher)
        {

            _dbContext = dbContext;
            _publisher = publisher;
        }


        public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default)
        {
            List<OutboxMessage> messages = await _dbContext.Set<OutboxMessage>()
                .Where(m => m.ProcessedOnUtc == null)
                .Take(20)
                .ToListAsync(context.CancellationToken);
            foreach (OutboxMessage outboxMessage in messages)
            {
                Type? eventType = Type.GetType(outboxMessage.Type);
                if (eventType is null)
                    continue;
                DomainEvent? domainEvent = JsonSerializer.Deserialize(outboxMessage.Content, eventType) as DomainEvent;
                if (domainEvent is null)
                    continue;
                try
                {
                    await _publisher.Publish(domainEvent, context.CancellationToken);
                    outboxMessage.ProcessedOnUtc = DateTime.UtcNow;
                    await _dbContext.SaveChangesAsync(cancellationToken);

                }
                catch (Exception ex )
                {
                    outboxMessage.Error = ex.Message;
                    await _dbContext.SaveChangesAsync(cancellationToken);
                }
            }


        }
    }
}
