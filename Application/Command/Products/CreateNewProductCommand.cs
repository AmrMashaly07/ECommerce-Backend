using Application.Abstraction.Messaging;

namespace Application.Command.Products;

public sealed record CreateNewProductCommand(
    string Name,
    decimal Price
    )
    : ICommand
{
}
