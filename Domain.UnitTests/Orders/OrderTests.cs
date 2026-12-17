using Domain.Entities.Order;
using Domain.Events;

namespace Domain.UnitTests.Orders;

public class OrderTests
{
    [Theory]
    [ClassData(typeof(OrderCreateTestData))]

    public void Create_Should_AddDomainEvent(Guid customerId)
    {
        //Act
        var order = Order.Create(Guid.NewGuid(),customerId,DateTime.UtcNow,OrderStatus.Pending);
        //Assert
        Assert.NotEmpty(order.GetDomainEvents().OfType<OrderCreatedDomainEvent>());

    }

    public class OrderCreateTestData : TheoryData<Guid>
    {
        public OrderCreateTestData()
        {
            Add(Guid.NewGuid());
        }

    }
}
