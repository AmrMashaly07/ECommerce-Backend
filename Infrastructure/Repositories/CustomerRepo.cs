using Application.Abstraction.IRepositories;
using Domain.Entities.Customer;
using Domain.Shared;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CustomerRepo : ICustomerRepo
{
    private readonly ApplicationDbContext _context;

    public CustomerRepo(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddCustomerAsync(Customer customer, CancellationToken cancellationToken)
    {
        await _context.Customers.AddAsync(customer, cancellationToken);
    }

    public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
    {
        return await _context.Customers.AsNoTracking().ToListAsync();
    }

    public async Task<Customer> GetCustomerByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var customer = await _context.Customers.FirstOrDefaultAsync(c => c.UserId == id, cancellationToken);
        if (customer == null)
        {
           return Result<Customer>.Failure(Error.NullValue).Value!;
        }
        return customer;
    }
}
    

