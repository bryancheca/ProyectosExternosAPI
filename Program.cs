using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using ProyectosExternosApi.Common.Errores;
using ProyectosExternosApi.Common.Json;
using ProyectosExternosApi.Common.Seguridad;
using ProyectosExternosApi.Common.Tiempo;
using ProyectosExternosApi.Configuracion;
using ProyectosExternosApi.Data;
using ProyectosExternosApi.Middlewares;
using ProyectosExternosApi.Services;

var builder = WebApplication.CreateBuilder(args);

// El frontend Angular espera los nombres de campo en camelCase, igual que el cuerpo de las respuestas.
// Se preservan los segmentos separados por punto y los índices entre corchetes: "Sitios[0].DireccionExacta"
// se convierte en "sitios[0].direccionExacta".
static string NombreCampoJson(string clave)
{
    if (string.IsNullOrEmpty(clave))
    {
        return string.Empty;
    }

    var segmentos = clave.Split('.');

    for (var i = 0; i < segmentos.Length; i++)
    {
        var segmento = segmentos[i];
        var corchete = segmento.IndexOf('[');
        var nombre = corchete >= 0 ? segmento.Substring(0, corchete) : segmento;
        var indices = corchete >= 0 ? segmento.Substring(corchete) : string.Empty;

        segmentos[i] = nombre.Length == 0
            ? indices
            : JsonNamingPolicy.CamelCase.ConvertName(nombre) + indices;
    }

    return string.Join('.', segmentos);
}

// ----- Servicios -----

builder.Services
    .AddControllers()
    .AddJsonOptions(o => JsonConfiguracion.Aplicar(o.JsonSerializerOptions))
    .ConfigureApiBehaviorOptions(o =>
    {
        // Los errores de [ApiController] salen con el mismo ErrorResponse que produce el middleware
        // de excepciones; el front nunca ve un ProblemDetails.
        o.InvalidModelStateResponseFactory = contexto =>
        {
            var detalles = new List<ErrorDetalle>();

            foreach (var entrada in contexto.ModelState)
            {
                var errores = entrada.Value?.Errors;
                if (errores is null || errores.Count == 0)
                {
                    continue;
                }

                var campo = NombreCampoJson(entrada.Key);

                foreach (var error in errores)
                {
                    detalles.Add(new ErrorDetalle
                    {
                        Campo = campo,
                        Mensaje = string.IsNullOrWhiteSpace(error.ErrorMessage)
                            ? "El valor proporcionado no es válido."
                            : error.ErrorMessage
                    });
                }
            }

            var errorResponse = new ErrorResponse
            {
                TraceId = contexto.HttpContext.TraceIdentifier,
                Codigo = CodigosError.Validacion,
                Mensaje = "La solicitud contiene errores de validación.",
                Detalles = detalles
            };

            return new BadRequestObjectResult(errorResponse)
            {
                ContentTypes = { "application/json" }
            };
        };
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opciones =>
{
    opciones.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Proyectos Externos - BYD Formulario de levantamiento tecnico",
        Version = "v1"
    });
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();

// ----- Opciones de configuración -----

builder.Services.AddOptions<CorsOptions>()
    .Bind(builder.Configuration.GetSection(CorsOptions.Seccion))
    .ValidateOnStart();
builder.Services.AddOptions<AlmacenamientoOptions>()
    .Bind(builder.Configuration.GetSection(AlmacenamientoOptions.Seccion))
    .ValidateOnStart();
builder.Services.AddOptions<FotosOptions>()
    .Bind(builder.Configuration.GetSection(FotosOptions.Seccion))
    .ValidateOnStart();
builder.Services.AddOptions<FormularioOptions>()
    .Bind(builder.Configuration.GetSection(FormularioOptions.Seccion))
    .ValidateOnStart();
builder.Services.AddOptions<CompletitudOptions>()
    .Bind(builder.Configuration.GetSection(CompletitudOptions.Seccion))
    .ValidateOnStart();
builder.Services.AddOptions<RecordatoriosOptions>()
    .Bind(builder.Configuration.GetSection(RecordatoriosOptions.Seccion))
    .ValidateOnStart();
builder.Services.AddOptions<CorteEdicionOptions>()
    .Bind(builder.Configuration.GetSection(CorteEdicionOptions.Seccion))
    .ValidateOnStart();
builder.Services.AddOptions<RelojOptions>()
    .Bind(builder.Configuration.GetSection(RelojOptions.Seccion))
    .ValidateOnStart();
builder.Services.AddOptions<NotificacionesOptions>()
    .Bind(builder.Configuration.GetSection(NotificacionesOptions.Seccion))
    .ValidateOnStart();
builder.Services.AddOptions<PruebasOptions>()
    .Bind(builder.Configuration.GetSection(PruebasOptions.Seccion))
    .ValidateOnStart();

// ----- Acceso a datos -----

// La cadena real nunca vive en appsettings.json: en desarrollo está en User Secrets y en servidor
// en una variable de entorno.
var cadenaConexion = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(cadenaConexion))
{
    throw new InvalidOperationException(
        "Falta ConnectionStrings:DefaultConnection. " +
        "En desarrollo: dotnet user-secrets set \"ConnectionStrings:DefaultConnection\" \"...\". " +
        "En servidor: variable de entorno ConnectionStrings__DefaultConnection.");
}

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(cadenaConexion));

// ----- Tiempo -----

builder.Services.AddSingleton(TimeProvider.System);

if (builder.Environment.IsProduction())
{
    builder.Services.AddScoped<IReloj, RelojSistema>();
}
else
{
    // Fuera de producción el reloj real queda como implementación interna y se expone decorado,
    // para poder simular fechas en pruebas manuales sin tocar el servidor de base de datos.
    builder.Services.AddScoped<RelojSistema>();
    builder.Services.AddScoped<IReloj>(sp => new RelojDesplazable(
        sp.GetRequiredService<RelojSistema>(),
        sp.GetRequiredService<IOptions<RelojOptions>>(),
        sp.GetRequiredService<IHttpContextAccessor>(),
        sp.GetRequiredService<ILogger<RelojDesplazable>>()));
}

// ----- Seguridad -----

builder.Services.AddScoped<IUsuarioActual, UsuarioActualHeader>();

// ----- CORS -----

var origenesCors = builder.Configuration
    .GetSection(CorsOptions.Seccion)
    .Get<CorsOptions>()?.Origenes ?? Array.Empty<string>();

if (origenesCors.Length == 0)
{
    origenesCors = new[] { "http://localhost:4200" };
}

builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy("PoliticaAngular", politica => politica
        .WithOrigins(origenesCors)
        .AllowAnyHeader()
        .AllowAnyMethod()
        .WithExposedHeaders("Content-Disposition"));
});

// ----- Servicios de aplicación -----

builder.Services.AddScoped<IEstadoReporteService, EstadoReporteService>();
builder.Services.AddScoped<ProyectosExternosApi.Services.Catalogos.ICatalogoService, ProyectosExternosApi.Services.Catalogos.CatalogoService>();
builder.Services.AddScoped<ProyectosExternosApi.Services.Formularios.IDiasHabilesService, ProyectosExternosApi.Services.Formularios.DiasHabilesService>();
builder.Services.AddScoped<ProyectosExternosApi.Services.Formularios.IEdicionFormularioGuard, ProyectosExternosApi.Services.Formularios.EdicionFormularioGuard>();

var app = builder.Build();

// ----- Pipeline -----

// Primero, para que cualquier excepción posterior salga como ErrorResponse.
app.UseExceptionHandlingMiddleware();

if (!app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (app.Environment.IsProduction())
{
    // Solo en producción: en desarrollo y pruebas el 307 de redirección rompe las llamadas
    // del frontend Angular y de Postman contra el endpoint http.
    app.UseHttpsRedirection();
}

app.UseCors("PoliticaAngular");

app.UseAuthorization();

app.MapControllers();

app.Run();
