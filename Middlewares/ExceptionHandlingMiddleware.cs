using System.Text.Json;
using ProyectosExternosApi.Common.Errores;
using ProyectosExternosApi.Common.Excepciones;
using ProyectosExternosApi.Common.Json;

namespace ProyectosExternosApi.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        /// <summary>499 Client Closed Request: no es estándar HTTP, pero es el código que usan los logs y nginx.</summary>
        private const int StatusSolicitudCanceladaPorCliente = 499;

        private const string MensajeErrorInterno = "Ocurrió un error inesperado.";
        private const string TipoContenidoJson = "application/json; charset=utf-8";

        private static readonly JsonSerializerOptions OpcionesJson = JsonConfiguracion.Crear();

        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            catch (AppException ex)
            {
                if (context.Response.HasStarted)
                {
                    _logger.LogWarning(
                        ex,
                        "Excepción controlada {Codigo} en {Metodo} {Path} con la respuesta ya iniciada",
                        ex.Codigo,
                        context.Request.Method,
                        context.Request.Path);
                    throw;
                }

                _logger.LogWarning(
                    ex,
                    "Excepción controlada {Codigo} en {Metodo} {Path}",
                    ex.Codigo,
                    context.Request.Method,
                    context.Request.Path);

                var cuerpo = new ErrorResponse
                {
                    TraceId = context.TraceIdentifier,
                    Codigo = ex.Codigo,
                    Mensaje = ex.Message,
                    Detalles = new List<ErrorDetalle>(ex.Detalles)
                };

                await EscribirRespuestaAsync(context, ex.CodigoHttp, cuerpo);
            }
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                _logger.LogInformation(
                    "El cliente canceló la solicitud {Metodo} {Path}",
                    context.Request.Method,
                    context.Request.Path);

                if (!context.Response.HasStarted)
                {
                    context.Response.StatusCode = StatusSolicitudCanceladaPorCliente;
                }
            }
            catch (Exception ex)
            {
                if (context.Response.HasStarted)
                {
                    _logger.LogError(
                        ex,
                        "Excepción no controlada en {Metodo} {Path} con la respuesta ya iniciada",
                        context.Request.Method,
                        context.Request.Path);
                    throw;
                }

                _logger.LogError(
                    ex,
                    "Excepción no controlada en {Metodo} {Path}",
                    context.Request.Method,
                    context.Request.Path);

                // Nunca se filtra el mensaje de la excepción al cliente.
                var cuerpo = new ErrorResponse
                {
                    TraceId = context.TraceIdentifier,
                    Codigo = CodigosError.ErrorInterno,
                    Mensaje = MensajeErrorInterno
                };

                await EscribirRespuestaAsync(context, StatusCodes.Status500InternalServerError, cuerpo);
            }
        }

        private static async Task EscribirRespuestaAsync(HttpContext context, int estado, ErrorResponse cuerpo)
        {
            context.Response.StatusCode = estado;
            context.Response.ContentType = TipoContenidoJson;
            context.Response.ContentLength = null;

            string json = JsonSerializer.Serialize(cuerpo, OpcionesJson);
            await context.Response.WriteAsync(json);
        }
    }

    public static class ExceptionHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder app)
        {
            return app.UseMiddleware<ExceptionHandlingMiddleware>();
        }
    }
}
