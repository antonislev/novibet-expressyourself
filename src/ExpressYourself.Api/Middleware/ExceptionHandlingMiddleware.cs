using ExpressYourself.Domain.Exceptions.IpExceptions;
using ExpressYourself.Infrastructure.Ip2c.Exceptions;

namespace ExpressYourself.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (InvalidIpAddressException ex)
        {
            await Write(context, StatusCodes.Status400BadRequest, ex.Message);
        }
        catch (Ip2cContractException ex)
        {
            logger.LogWarning(ex, "ip2c contract violation");
            await Write(context, StatusCodes.Status502BadGateway,
                "Upstream geolocation service returned an invalid response.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
            await Write(context, StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
        }
    }

    private static Task Write(HttpContext context, int status, string message)
    {
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(new { error = message });
    }
}