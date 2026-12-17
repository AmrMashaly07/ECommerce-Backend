using Application.Abstraction.Messaging;

namespace Application.Command.Registers;

public record UserRegisterCommend(
    string Email,
    string Password,
    string firstName,
    string lastName
    ) : ICommand;

