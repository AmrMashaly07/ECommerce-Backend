using Application.Abstraction.IRepositories;
using Application.Abstraction.Messaging;
using Domain.Shared;

namespace Application.Query;

internal class GetOrderByIdQueryHandler : IQueryHandler<GetOrderByIdQuery, GetOrderByIdQueryResponse>
{
    private readonly IOrderRepo _orderRepo;

    public GetOrderByIdQueryHandler(IOrderRepo orderRepo)
    {
        _orderRepo = orderRepo;
    }

    public async Task<Result<GetOrderByIdQueryResponse>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order =await _orderRepo.GetOrderByIdAsync(request.Id, cancellationToken);
        if (order == null)
        {
            return Result<GetOrderByIdQueryResponse>.Failure(Error.NullValue);
        }
        var totalAmount = order.OrderItems.Sum(item => item.Quantity * item.Price.Amount);

        var response = new GetOrderByIdQueryResponse(order.Id, order.Status.ToString(), order.OrderDate, totalAmount);
        return Result<GetOrderByIdQueryResponse>.Success(response);
    }
}
