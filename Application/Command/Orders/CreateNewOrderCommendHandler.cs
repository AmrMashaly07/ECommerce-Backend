using Application.Abstraction;
using Application.Abstraction.IRepositories;
using Application.Abstraction.Messaging;
using Domain.Entities.Order;
using Domain.Shared;

namespace Application.Command.Orders;

internal class CreateNewOrderCommandHandler : ICommandHandler<CreateNewOrderCommand>
{
    private readonly ICustomerRepo _customerRepo;
    private readonly IOrderRepo _orderRepo;
    private readonly IProductRepo _productRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserContext _userContext;
    public CreateNewOrderCommandHandler(IOrderRepo orderRepo, IUnitOfWork unitOfWork, IProductRepo productRepo, IUserContext userContext, ICustomerRepo customerRepo)
    {

        _orderRepo = orderRepo;
        _unitOfWork = unitOfWork;
        _productRepo = productRepo;
        _userContext = userContext;
        _customerRepo = customerRepo;
    }

    public async Task<Result> Handle(CreateNewOrderCommand request, CancellationToken cancellationToken = default)
    {
        var customer = await _customerRepo.GetCustomerByIdAsync(_userContext.UserId, cancellationToken);
        if (customer == null)
        {
            return Result.Failure(Error.NullValue);
        }
        var order = Order.Create(
            Guid.NewGuid(),
            customer.Id,
            DateTime.UtcNow,
            OrderStatus.Pending
             );

        foreach (var item in request.Items)
        {
            var product = await _productRepo.GetProductByIdAsync(item.productId, cancellationToken);
            if (product == null)
            {
                return Result.Failure(Error.NullValue);
            }

            order.AddOrderItem(item.productId, item.quantity, product.Price!);
        }
        await _orderRepo.AddOrderAsync(order, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);
        return Result.Success();


    }
}