using Application.Command.Orders;
using Application.Command.Payment;
using Application.Query;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MyAppApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrderController : ControllerBase
{
    private readonly ISender _sender;
    public OrderController(ISender sender)
    {
        _sender = sender;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateNewOrderCommand command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);
        if (result.IsSuccess)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }
    [Authorize]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOrderById( Guid id , CancellationToken cancellationToken)
    {
        var query = new GetOrderByIdQuery(id,cancellationToken);
        var result = await _sender.Send(query, cancellationToken);
        if (result.IsSuccess)
        {
            return Ok(result);
        }
        return NotFound(result);
    }
    [HttpPost("{orderId:guid}/pay")]
    public async Task<IActionResult> PayOrder(Guid orderId , CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new PayOrderCommend(orderId), cancellationToken);
        if (result.IsFailure)
            return BadRequest(result.Error);

        return Ok(new { PaymentReference = result.Value });



    }
}
