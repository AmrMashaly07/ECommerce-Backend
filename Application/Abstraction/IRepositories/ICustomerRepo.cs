using Domain.Entities.Customer;

namespace Application.Abstraction.IRepositories;

public interface ICustomerRepo
{
   Task<Customer> GetCustomerByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<Customer>> GetAllCustomersAsync();
    Task AddCustomerAsync(Customer customer, CancellationToken cancellationToken);
}
