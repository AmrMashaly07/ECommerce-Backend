using Application.Abstraction;
using Application.Abstraction.IRepositories;
using Application.Command;
using Application.Command.Orders;
using Domain.Shared;
using FluentAssertions;
using NSubstitute;

namespace Application.UnitTests.Orders;

public class CreateOrderCommandTests
{
    private readonly CreateNewOrderCommand _command = new (new List<OrderItemInput>{new OrderItemInput(Guid.NewGuid(), 1)});
    private readonly CreateNewOrderCommandHandler _handler;
    private readonly IOrderRepo _orderRepoMock;
    private readonly IProductRepo _productRepoMock;
    private readonly IUnitOfWork _unitOfWorkMock;
    private readonly IUserContext _userContextMock;
    private readonly ICustomerRepo _customerRepoMock;
    public CreateOrderCommandTests()
    {
        _orderRepoMock = Substitute.For<IOrderRepo>();
        _productRepoMock = Substitute.For<IProductRepo>();
        _unitOfWorkMock = Substitute.For<IUnitOfWork>();
        _userContextMock = Substitute.For<IUserContext>();
        _customerRepoMock = Substitute.For<ICustomerRepo>();
        _handler = new CreateNewOrderCommandHandler(_orderRepoMock, _unitOfWorkMock, _productRepoMock, _userContextMock, _customerRepoMock);
    }
    [Fact]
    public async Task Handle_Should_ReturnError_WhenProductIsNull()
    {
       // Arrange
        CreateNewOrderCommand command = _command with { Items = new List<OrderItemInput>() };

        // Act
        Result result = await _handler.Handle(command, default);
        // Assert
        result.Error.Should().Be(Error.NullValue);

    }


}
