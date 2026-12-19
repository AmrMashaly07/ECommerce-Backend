using Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics;

namespace Application.Behavior;

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        _logger.LogInformation(
            "Starting request {RequestName}", requestName
            );
        var stopWatch = Stopwatch.StartNew();

        var result = await next();
        stopWatch.Stop();
        if (result.IsFailure)
        {
            _logger.LogWarning(
           "Request {RequestName} failed with {Error} in {ElapsedMs} ms", requestName,result.Error ,stopWatch.ElapsedMilliseconds
           );
            return result;
        }
        _logger.LogInformation(
           "Completed request {RequestName} in {ElapsedMs} ms", requestName,stopWatch.ElapsedMilliseconds
           );
        return result;


    }
}
