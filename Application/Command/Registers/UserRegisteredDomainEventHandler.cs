using Domain.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Command.Registers;

internal class UserRegisteredDomainEventHandler : INotificationHandler<UserRegisteredDomainEvent>
{
    private readonly ILogger<UserRegisteredDomainEventHandler> _logger;

    public UserRegisteredDomainEventHandler(ILogger<UserRegisteredDomainEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(UserRegisteredDomainEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("User registered: {UserId}", notification.UserId);
        return Task.CompletedTask;
    }
}
