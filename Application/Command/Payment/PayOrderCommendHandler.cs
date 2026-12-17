using Application.Abstraction.IRepositories;
using Application.Abstraction.Messaging;
using Application.Abstraction.Services;
using Domain.Shared;

namespace Application.Command.Payment;

internal sealed class PayOrderCommendHandler : ICommandHandler<PayOrderCommend,string>
{
    private readonly IOrderRepo _orderRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPaymentService _paymentService;


    public PayOrderCommendHandler(IOrderRepo orderRepo, IUnitOfWork unitOfWork, IPaymentService paymentService)
    {
        _orderRepo = orderRepo;
        _unitOfWork = unitOfWork;
        _paymentService = paymentService;
    }

    public async Task<Result<string>> Handle(PayOrderCommend request, CancellationToken cancellationToken)
    {
         
        var order = await _orderRepo.GetOrderByIdAsync(request.OrderId, cancellationToken);
        if (order is null)
            return Result<string>.Failure(Error.NullValue);
        var totalAmount = order.OrderItems.Sum(item => item.Price.Amount * item.Quantity);
        var paymentResult = await _paymentService.PayAsync(order.Id, totalAmount, cancellationToken);
        if (paymentResult.IsFailure)
            return paymentResult;

        var markPaidResult =order.MarkAsPaid(paymentResult.Value!,totalAmount);
        if (markPaidResult.IsFailure)
            return Result<string>.Failure(Error.InvalidValue);
        await _unitOfWork.CommitAsync(cancellationToken);
        return Result<string>.Success(paymentResult.Value!);
    }
}

