using Application.Abstraction.Messaging;

namespace Application.Command.Payment;

public record PayOrderCommend(Guid OrderId) : ICommand<string>;


