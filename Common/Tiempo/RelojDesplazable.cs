using System.Globalization;
using Microsoft.Extensions.Options;
using ProyectosExternosApi.Common.Excepciones;
using ProyectosExternosApi.Configuracion;

namespace ProyectosExternosApi.Common.Tiempo
{
    /// <summary>
    /// Decorador de <see cref="IReloj"/> que permite adelantar el tiempo en ambientes de prueba,
    /// ya sea con la cabecera X-Fecha-Simulada (por solicitud) o con Reloj:DesplazamientoDias (global).
    /// Con Reloj:DesplazamientoPermitido en false delega tal cual al reloj interno.
    /// </summary>
    public class RelojDesplazable : IReloj
    {
        public const string CabeceraFechaSimulada = "X-Fecha-Simulada";

        private const string FormatoFechaSimulada = "yyyy-MM-dd";

        private readonly IReloj _interno;
        private readonly IOptions<RelojOptions> _opciones;
        private readonly IHttpContextAccessor _accesoContextoHttp;
        private readonly ILogger<RelojDesplazable> _logger;

        public RelojDesplazable(
            IReloj interno,
            IOptions<RelojOptions> opciones,
            IHttpContextAccessor accesoContextoHttp,
            ILogger<RelojDesplazable> logger)
        {
            _interno = interno;
            _opciones = opciones;
            _accesoContextoHttp = accesoContextoHttp;
            _logger = logger;
        }

        public DateTimeOffset Ahora => Calcular();

        public DateTime AhoraSql => Calcular().DateTime;

        public DateOnly Hoy => DateOnly.FromDateTime(Calcular().DateTime);

        private DateTimeOffset Calcular()
        {
            DateTimeOffset real = _interno.Ahora;
            RelojOptions opciones = _opciones.Value;

            if (!opciones.DesplazamientoPermitido)
            {
                return real;
            }

            DateOnly? fechaSimulada = LeerCabeceraFechaSimulada();
            if (fechaSimulada.HasValue)
            {
                DateOnly fecha = fechaSimulada.Value;
                var simulado = new DateTimeOffset(
                    fecha.Year,
                    fecha.Month,
                    fecha.Day,
                    real.Hour,
                    real.Minute,
                    real.Second,
                    real.Millisecond,
                    ZonaEcuador.Offset);

                _logger.LogWarning(
                    "Reloj desplazado por la cabecera {Cabecera}. Fecha efectiva: {FechaEfectiva}",
                    CabeceraFechaSimulada,
                    simulado.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));

                return simulado;
            }

            if (opciones.DesplazamientoDias != 0)
            {
                DateTimeOffset desplazado = real.AddDays(opciones.DesplazamientoDias);

                _logger.LogWarning(
                    "Reloj desplazado {DesplazamientoDias} día(s) por configuración. Fecha efectiva: {FechaEfectiva}",
                    opciones.DesplazamientoDias,
                    desplazado.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));

                return desplazado;
            }

            return real;
        }

        private DateOnly? LeerCabeceraFechaSimulada()
        {
            HttpContext? contexto = _accesoContextoHttp.HttpContext;
            if (contexto == null)
            {
                return null;
            }

            if (!contexto.Request.Headers.TryGetValue(CabeceraFechaSimulada, out var valores))
            {
                return null;
            }

            string texto = valores.ToString();
            if (string.IsNullOrWhiteSpace(texto))
            {
                return null;
            }

            if (!DateOnly.TryParseExact(
                    texto.Trim(),
                    FormatoFechaSimulada,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateOnly fecha))
            {
                throw new ValidacionException(
                    "fechaSimulada",
                    $"La cabecera {CabeceraFechaSimulada} debe tener el formato {FormatoFechaSimulada}.");
            }

            return fecha;
        }
    }
}
