using Application.Abstraction.Messaging;

namespace Application.Command.Logins;

public record LoginCommend(
    string Email,
    string Password
    ) : ICommand<string>;


