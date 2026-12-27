using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Ritmo.Api.Middleware;

public class DatabaseExceptionMiddleware(RequestDelegate next, ILogger<DatabaseExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException postgres && postgres.SqlState is "23505" or "22001" or "22003" or "23503" or "23514")
        {
            logger.LogWarning(ex, "Falha de validação no banco ao salvar dados.");
            context.Response.StatusCode = postgres.SqlState == "23505"
                ? StatusCodes.Status409Conflict
                : StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new
            {
                message = postgres.SqlState == "23505"
                    ? "Já existe um registro com estes dados."
                    : "Dados inválidos ou fora do limite permitido."
            });
        }
    }
}
