using ProyectosExternosApi.Common.Errores;

namespace ProyectosExternosApi.Common.Excepciones
{
    /// <summary>
    /// 409 Conflict con el código de negocio que se indique
    /// (FORMULARIO_BLOQUEADO, PLAZO_EDICION_FINALIZADO, FORMULARIO_NO_EDITABLE, FORMULARIO_INCOMPLETO...).
    /// </summary>
    public class ReglaNegocioException : AppException
    {
        public ReglaNegocioException(string codigo, string mensaje)
            : base(codigo, StatusCodes.Status409Conflict, mensaje)
        {
        }

        public ReglaNegocioException(string codigo, string mensaje, IEnumerable<ErrorDetalle> detalles)
            : base(codigo, StatusCodes.Status409Conflict, mensaje, detalles)
        {
        }
    }
}
