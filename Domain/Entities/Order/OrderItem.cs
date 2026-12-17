using Domain.Entities.Product;
using Domain.Primitive;

namespace Domain.Entities.Order;

public class OrderItem : AggregateRoot
{
    internal OrderItem(Guid orderId, Guid productId, int quantity, Money price)
    {
        OrderId = orderId;
        ProductId = productId;
        Quantity = quantity;
        Price = price;
    }
    private OrderItem()
    {
    }

    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public Money Price { get; private set; } = null!;



}
