using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ExcepcionNegocio ex)
        {
            await EscribirRespuesta(context, StatusCodes.Status400BadRequest, ex.Message);
        }
        catch (ExcepcionNoEncontrado ex)
        {
            await EscribirRespuesta(context, StatusCodes.Status404NotFound, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado procesando la solicitud.");
            await EscribirRespuesta(context, StatusCodes.Status500InternalServerError, "Ocurrió un error interno en el servidor.");
        }
    }

    private static async Task EscribirRespuesta(HttpContext context, int codigoEstado, string mensaje)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = codigoEstado;
        var respuesta = Respuesta<object?>.Fallo(mensaje);
        await context.Response.WriteAsJsonAsync(respuesta);
    }
}
