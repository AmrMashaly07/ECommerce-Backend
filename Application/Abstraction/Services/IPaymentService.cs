using Domain.Shared;

namespace Application.Abstraction.Services;

public interface IPaymentService
{
    Task<Result<string>> PayAsync(Guid orderId, decimal amount, CancellationToken cancellationToken = default);

}
