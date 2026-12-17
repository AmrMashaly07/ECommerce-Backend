using Application.Abstraction.IRepositories;
using Domain.Entities.Order;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class OrderRepo : IOrderRepo
{
    private readonly ApplicationDbContext _context;

    public OrderRepo(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddOrderAsync(Order order, CancellationToken cancellationToken)
    {
        await _context.Orders.AddAsync(order, cancellationToken);
    }

    public Task<IEnumerable<Order>> GetAllOrdersAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Order> GetOrderByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await _context.Orders.AsNoTracking().Where(o => o.Id == id)
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(cancellationToken);

        return order!;
    }

    public async Task RemoveOrderAsync(Guid id)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);
        if (order != null)
        {
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateOrderAsync(Guid id, Order order)
    {
        var existingOrder = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);
        if (existingOrder != null)
        {
            _context.Entry(existingOrder).CurrentValues.SetValues(order);
            await _context.SaveChangesAsync();
        }
    }
  }

