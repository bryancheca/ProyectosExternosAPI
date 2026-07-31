using System.Globalization;
using ProyectosExternosApi.Common.Excepciones;

namespace ProyectosExternosApi.Common.Seguridad
{
    /// <summary>
    /// Implementación provisional: lee la cabecera X-Usuario-Id. Si no viene, asume el usuario 1
    /// (mfernandez), el único sembrado en tbl_Usuarios. No consulta la base, así que
    /// <see cref="NombreUsuario"/> siempre es null.
    /// </summary>
    public class UsuarioActualHeader : IUsuarioActual
    {
        public const string CabeceraUsuarioId = "X-Usuario-Id";

        private const int IdUsuarioPorDefecto = 1;

        private readonly IHttpContextAccessor _accesoContextoHttp;

        public UsuarioActualHeader(IHttpContextAccessor accesoContextoHttp)
        {
            _accesoContextoHttp = accesoContextoHttp;
        }

        public int? IdUsuario => LeerIdUsuario();

        public string? NombreUsuario => null;

        private int LeerIdUsuario()
        {
            HttpContext? contexto = _accesoContextoHttp.HttpContext;
            if (contexto == null)
            {
                return IdUsuarioPorDefecto;
            }

            if (!contexto.Request.Headers.TryGetValue(CabeceraUsuarioId, out var valores))
            {
                return IdUsuarioPorDefecto;
            }

            string texto = valores.ToString();
            if (string.IsNullOrWhiteSpace(texto))
            {
                return IdUsuarioPorDefecto;
            }

            if (!int.TryParse(texto.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0)
            {
                throw new ValidacionException(
                    "usuarioActual",
                    $"La cabecera {CabeceraUsuarioId} debe ser un entero positivo.");
            }

            return id;
        }
    }
}
