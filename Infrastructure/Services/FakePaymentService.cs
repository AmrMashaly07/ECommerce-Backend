using Application.Abstraction.Services;
using Domain.Shared;

namespace Infrastructure.Services;

public class FakePaymentService : IPaymentService
{
    public Task<Result<string>> PayAsync(Guid orderId, decimal amount, CancellationToken cancellationToken = default)
    {
        if(amount<=0)
        {
            var error = new Error("Payment.InvalidAmount", "Amount Must Be Greater Than Zero ");
            return Task.FromResult(Result<string>.Failure(error));
        }

        string fakeNumber = $"FAKE-{Guid.NewGuid().ToString().ToUpperInvariant}";
        return Task.FromResult(Result<string>.Success(fakeNumber));
    }
}
