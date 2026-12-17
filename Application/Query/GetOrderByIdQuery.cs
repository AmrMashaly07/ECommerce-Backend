using Application.Abstraction.Messaging;
using Domain.Entities.Order;

namespace Application.Query;

public sealed record GetOrderByIdQuery(Guid Id, CancellationToken cancellationToken) : IQuery<GetOrderByIdQueryResponse>;

public sealed record GetOrderByIdQueryResponse(Guid Id,string Status,DateTime OrderDate, decimal TotalAmount)
{
}
