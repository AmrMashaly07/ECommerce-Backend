using Application.Abstraction.Messaging;

namespace Application.Command.Orders;

public record CreateNewOrderCommand( List<OrderItemInput> Items) :ICommand
{
}
public record OrderItemInput(Guid productId, int quantity)
{ }

