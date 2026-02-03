using ParkingManagement.Application.Common.Exceptions;
using ParkingManagement.Domain.Exceptions;
using System.Net;
using System.Text.Json;

namespace ParkingManagement.API.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next; // Definit un objet qui va pouvoir transferer la requete au middleware suivant
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var code = HttpStatusCode.InternalServerError;
        var result = string.Empty;

        switch (exception)
        {
            case ValidationException validationException:
                code = HttpStatusCode.BadRequest;
                result = JsonSerializer.Serialize(new
                {
                    error = "Erreur de validation",
                    message = validationException.Message,
                    errors = validationException.Errors,
                    type = "VALIDATION_ERROR"
                });
                break;

            case NotFoundException notFoundException:
                code = HttpStatusCode.NotFound;
                result = JsonSerializer.Serialize(new
                {
                    error = "Ressource non trouvée",
                    message = notFoundException.Message,
                    entity = notFoundException.Entity,
                    key = notFoundException.Key,
                    type = "NOT_FOUND_ERROR"
                });
                break;

            case DomainException domainException:
                code = HttpStatusCode.BadRequest;
                result = JsonSerializer.Serialize(new
                {
                    error = "Erreur métier",
                    message = domainException.Message,
                    code = domainException.Code,
                    type = "DOMAIN_ERROR"
                });
                break;

            case BusinessRuleException businessException:
                code = HttpStatusCode.Conflict;
                result = JsonSerializer.Serialize(new
                {
                    error = "Règle métier violée",
                    message = businessException.Message,
                    code = businessException.Code,
                    type = "BUSINESS_RULE_ERROR"
                });
                break;

            default:
                _logger.LogError(exception, "Une erreur inattendue s'est produite");
                result = JsonSerializer.Serialize(new
                {
                    error = "Erreur interne du serveur",
                    message = _env.IsDevelopment() ? exception.Message : "Une erreur est survenue",
                    detail = _env.IsDevelopment() ? exception.StackTrace : null,
                    type = "INTERNAL_SERVER_ERROR"
                });
                break;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)code;
        await context.Response.WriteAsync(result);
    }
}