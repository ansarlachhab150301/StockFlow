
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Api.Errors;

public class DomainExceptionHandler(
    IProblemDetailsService problemDetails,
    ILogger<DomainExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext ctx,
        Exception ex,
        CancellationToken ct)
    {
        var (status, title) = ex switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "Ressource introuvable"),
            ConflictException => (StatusCodes.Status409Conflict, "Conflit"),
            BusinessRuleException => (StatusCodes.Status422UnprocessableEntity, "Règle métier non respectée"),
            UnauthorizedException => (StatusCodes.Status401Unauthorized, "Authentification refusée"),
            _ => (0, "")
        };

        if (status == 0)
            return false;

        logger.LogWarning(
            "Refus métier {Status} sur {Method} {Path} : {Reason}",
            status,
            ctx.Request.Method,
            ctx.Request.Path,
            ex.Message);

        ctx.Response.StatusCode = status;

        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = ctx,
            Exception = ex,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = ex.Message
            }
        });
    }
}
