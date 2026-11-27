using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using NardiTech.TradeVerify.Application.Exceptions;
using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (ValidationException exception)
        {
            await WriteProblem(
                context,
                StatusCodes.Status400BadRequest,
                "Validation failed",
                "One or more fields are invalid.",
                exception.Errors.Select(error => new { field = error.PropertyName, message = error.ErrorMessage }));
        }
        catch (NotFoundException exception)
        {
            await WriteProblem(context, StatusCodes.Status404NotFound, "Not found", exception.Message, null);
        }
        catch (ConflictException exception)
        {
            await WriteProblem(context, StatusCodes.Status409Conflict, "Conflict", exception.Message, null);
        }
        catch (DomainException exception)
        {
            await WriteProblem(context, StatusCodes.Status422UnprocessableEntity, "The trade could not be processed", exception.Message, null);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteProblem(context, StatusCodes.Status500InternalServerError, "Unexpected error", "The request could not be completed.", null);
        }
    }

    private static async Task WriteProblem(HttpContext context, int status, string title, string detail, object? errors)
    {
        context.Response.StatusCode = status;
        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };
        if (errors is not null)
        {
            problem.Extensions["errors"] = errors;
        }

        await context.Response.WriteAsJsonAsync(problem);
    }
}
