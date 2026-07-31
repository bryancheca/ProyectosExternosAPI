using ProyectosExternosApi.Common.Errores;

namespace ProyectosExternosApi.Common.Excepciones
{
    /// <summary>400 VALIDACION (o el código que se indique explícitamente).</summary>
    public class ValidacionException : AppException
    {
        private const string MensajePorDefecto = "La solicitud contiene errores de validación.";

        public ValidacionException(string mensaje)
            : base(CodigosError.Validacion, StatusCodes.Status400BadRequest, mensaje)
        {
        }

        public ValidacionException(string campo, string mensaje)
            : base(CodigosError.Validacion,
                   StatusCodes.Status400BadRequest,
                   mensaje,
                   new[] { new ErrorDetalle(campo, mensaje) })
        {
        }

        public ValidacionException(IEnumerable<ErrorDetalle> detalles)
            : base(CodigosError.Validacion, StatusCodes.Status400BadRequest, MensajePorDefecto, detalles)
        {
        }

        public ValidacionException(string mensaje, IEnumerable<ErrorDetalle> detalles)
            : base(CodigosError.Validacion, StatusCodes.Status400BadRequest, mensaje, detalles)
        {
        }

        public ValidacionException(string codigo, string mensaje, IEnumerable<ErrorDetalle> detalles)
            : base(codigo, StatusCodes.Status400BadRequest, mensaje, detalles)
        {
        }
    }
}
