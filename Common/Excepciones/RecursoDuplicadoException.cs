using ProyectosExternosApi.Common.Errores;

namespace ProyectosExternosApi.Common.Excepciones
{
    /// <summary>409 RECURSO_DUPLICADO.</summary>
    public class RecursoDuplicadoException : AppException
    {
        public RecursoDuplicadoException(string mensaje)
            : base(CodigosError.RecursoDuplicado, StatusCodes.Status409Conflict, mensaje)
        {
        }

        public RecursoDuplicadoException(string mensaje, IEnumerable<ErrorDetalle> detalles)
            : base(CodigosError.RecursoDuplicado, StatusCodes.Status409Conflict, mensaje, detalles)
        {
        }
    }
}
