using Application.Abstraction.Messaging;
using Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Query
{
    public sealed record GetProductByIdQuery(Guid Id,CancellationToken cancellationToken) : IQuery<GetProductByIdQueryResponse>
    {
    }
    public sealed record GetProductByIdQueryResponse(Guid Id, string Name, Money Price)
    {
    }
}
