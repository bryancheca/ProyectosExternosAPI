using ProyectosExternosApi.Common.Errores;

namespace ProyectosExternosApi.Common.Excepciones
{
    /// <summary>400 ARCHIVO_INVALIDO. Con el constructor de tres parámetros sirve también para 415 TIPO_CONTENIDO_NO_SOPORTADO.</summary>
    public class ArchivoInvalidoException : AppException
    {
        public ArchivoInvalidoException(string mensaje)
            : base(CodigosError.ArchivoInvalido, StatusCodes.Status400BadRequest, mensaje)
        {
        }

        public ArchivoInvalidoException(string campo, string mensaje)
            : base(CodigosError.ArchivoInvalido,
                   StatusCodes.Status400BadRequest,
                   mensaje,
                   new[] { new ErrorDetalle(campo, mensaje) })
        {
        }

        public ArchivoInvalidoException(string codigo, int codigoHttp, string mensaje)
            : base(codigo, codigoHttp, mensaje)
        {
        }
    }
}
