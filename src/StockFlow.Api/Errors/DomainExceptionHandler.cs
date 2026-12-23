
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Api.Errors;

public class DomainExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext ctx,
        Exception ex,
        CancellationToken ct)
    {
        Console.WriteLine("========== CUSTOM HANDLER ==========");
        Console.WriteLine($"Exception: {ex.GetType().FullName}");
        Console.WriteLine($"Message: {ex.Message}");

        var (status, title) = ex switch
        {
            UnauthorizedException => (StatusCodes.Status401Unauthorized, "Authentification refusée"),
            NotFoundException =>
                (404, "Ressource introuvable"),

            ConflictException =>
                (409, "Conflit"),

            BusinessRuleException =>
                (422, "Règle métier non respectée"),

            _ => (0, "")
        };

        if (status == 0)
        {
            Console.WriteLine("Exception non reconnue.");
            return false;
        }

        ctx.Response.StatusCode = status;

        var problem = new ProblemDetails
        {
            Type = "about:blank",
            Title = title,
            Status = status,
            Detail = ex.Message,
            Instance = ctx.Request.Path
        };

        await ctx.Response.WriteAsJsonAsync(problem, ct);

        Console.WriteLine("========== RESPONSE WRITTEN ==========");

        return true;
    }
}
