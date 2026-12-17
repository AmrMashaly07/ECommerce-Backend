using Domain.Entities.Order;

namespace Application.Abstraction.IRepositories;

public interface IOrderRepo
{
    Task<Order> GetOrderByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<Order>> GetAllOrdersAsync();
    Task AddOrderAsync(Order order, CancellationToken cancellationToken);
    Task UpdateOrderAsync(Guid id, Order order);
    Task RemoveOrderAsync(Guid id);





}
