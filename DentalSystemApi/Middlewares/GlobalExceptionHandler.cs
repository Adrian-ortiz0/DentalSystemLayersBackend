using DentalSystemDomain.Exceptions;
using System.Net;
using System.Text.Json;

namespace DentalSystemApi.Middlewares
{
    public class GlobalExceptionHandler : IMiddleware
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
            => _logger = logger;

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);

                if (!context.Response.HasStarted)
                {
                    if (context.Response.StatusCode == StatusCodes.Status401Unauthorized)
                    {
                        await WriteErrorResponse(context, HttpStatusCode.Unauthorized, "No autorizado",
                            "Token inválido, expirado o no proporcionado.", "AUTH_401");
                    }
                    else if (context.Response.StatusCode == StatusCodes.Status403Forbidden)
                    {
                        await WriteErrorResponse(context, HttpStatusCode.Forbidden, "Acceso denegado",
                            "No tiene permisos para acceder a este recurso.", "AUTH_403");
                    }
                }
            }
            catch (ModelValidationException e)
            {
                _logger.LogError(e, e.Message);

                context.Response.Clear();
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = StatusCodes.Status400BadRequest;

                var response = new
                {
                    title = e.Detail.Title ?? "Errores de validación",
                    errorCode = e.Detail.ErrorCode,
                    statusCode = StatusCodes.Status400BadRequest,
                    errors = e.Detail.Errors
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
            catch (RecordNotFoundException e)
            {
                await HandleDomainException(context, e, HttpStatusCode.NotFound, "Registro no encontrado", e.ErrorCode);
            }
            catch (RecordDuplicatedException e)
            {
                await HandleDomainException(context, e, HttpStatusCode.Conflict, "Registro duplicado", e.ErrorCode);
            }
            catch (BussinessException e)
            {
                await HandleDomainException(context, e, HttpStatusCode.BadRequest, "Excepción de negocio", e.ErrorCode);
            }
            catch (ResourceNotAllowedException e)
            {
                await HandleDomainException(context, e, HttpStatusCode.Forbidden, "Operación no permitida", e.ErrorCode);
            }
            catch (UserAlreadyExistsException e)
            {
                await HandleDomainException(context, e, HttpStatusCode.Conflict, "Usuario duplicado", e.ErrorCode);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error no controlado");

                await WriteErrorResponse(context, HttpStatusCode.InternalServerError,
                    "Error no controlado",
                    "Error inesperado, contacte con el administrador",
                    "0x0001", e.InnerException?.ToString());
            }
        }

        private async Task HandleDomainException(HttpContext context, Exception e, HttpStatusCode code, string title, string errorCode)
        {
            _logger.LogError(e, e.Message);
            await WriteErrorResponse(context, code, title, e.Message, errorCode);
        }

        private async Task WriteErrorResponse(HttpContext context, HttpStatusCode code, string title, string detail, string? errorCode = null, string? exception = null)
        {
            if (context.Response.HasStarted) return;

            context.Response.Clear();
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)code;

            var response = new
            {
                title,
                detail,
                errorCode,
                statusCode = (int)code,
                exception
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
