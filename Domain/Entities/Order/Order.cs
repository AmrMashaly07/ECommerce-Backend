using Domain.Entities.Product;
using Domain.Events;
using Domain.Primitive;
using Domain.Shared;
using System.Data;


namespace Domain.Entities.Order;

public class Order : AggregateRoot
{
    private readonly HashSet<OrderItem> _orderItem = new();
    private Order(Guid id, Guid customerId, DateTime orderDate, OrderStatus status)
    {
        Id = id;
        CustomerId = customerId;
        OrderDate = orderDate;
        Status = status;
    }

    private Order()
    {
    }
    public Guid CustomerId { get; private set; }
   
    public DateTime OrderDate { get; private set; } = DateTime.UtcNow;
    public OrderStatus Status { get; private set; } 

    public IReadOnlyCollection<OrderItem> OrderItems => _orderItem;
    public static Order Create(Guid id,Guid customerId, DateTime orderDate, OrderStatus status)
    {
        var order = new Order(id, customerId, orderDate, status);
           
        order.AddDomainEvent(new OrderCreatedDomainEvent( Guid.NewGuid(),order.Id));

        return order;
    }

    public void AddOrderItem(Guid productId, int quantity, Money Price)
    {
        var orderItem = new OrderItem(Id, productId, quantity, Price);
        _orderItem.Add(orderItem);
    }
    public void RemoveOrderItem(Guid orderItemId)
    {
        var orderItem = _orderItem.FirstOrDefault(item => item.Id == orderItemId);
        if (orderItem != null)
        {
            _orderItem.Remove(orderItem);
            AddDomainEvent(new OrderItemRemovedDomainEvent(Guid.NewGuid(),Id, orderItemId));
        }
        return;
    }
    public Result MarkAsPaid(string PaymentNumber,decimal PaidAmount)
    {
        if (Status != OrderStatus.Pending)
            return Result.Failure(new Error("Invalid Paid", "Order Must be Pending"));

        Status = OrderStatus.Paid;
        AddDomainEvent(new OrderPaidDomainEvent(Id, PaymentNumber, PaidAmount));

        return Result.Success();


    }
    public Result MarkAsShipped()
    {
        if (Status != OrderStatus.Paid)
            return Result.Failure(new Error("Invalid Shipped", "Order Must be Paid"));

        Status = OrderStatus.Shipped;

        return Result.Success();


    }
    public Result MarkAsCancel( string? Reason)
    {
        if (Status == OrderStatus.Shipped || Status == OrderStatus.Delivered)
            return Result.Failure(new Error("Invalid Cancel Order ", "Order Has Been Shipped Cannot Cancel"));

        Status = OrderStatus.Paid;
        AddDomainEvent(new OrderCancelledDomainEvent(Id, Reason));

        return Result.Success();


    }


}
public  enum OrderStatus
{
    Pending ,
    Paid,
    Shipped,
    Delivered,
    Cancelled
}
