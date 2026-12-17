using Application.Abstraction.IRepositories;
using Application.Abstraction.Messaging;
using Domain.Shared;

namespace Application.Query;

public sealed class GetProductByIdQueryHandler : IQueryHandler<GetProductByIdQuery, GetProductByIdQueryResponse>
{
    private readonly IProductRepo _productRepo;

    public GetProductByIdQueryHandler(IProductRepo productRepo)
    {
        _productRepo = productRepo;
    }

    public async Task<Result<GetProductByIdQueryResponse>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
       var product = await _productRepo.GetProductByIdAsync(request.Id, cancellationToken);
        if (product is null)
        {
            return Result<GetProductByIdQueryResponse>.Failure(Error.NullValue);
        }
        var response = new GetProductByIdQueryResponse(product.Id, product.Name!,product.Price!);
        return Result<GetProductByIdQueryResponse>.Success(response);
    }
}
