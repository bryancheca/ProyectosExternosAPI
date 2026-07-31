using ProyectosExternosApi.Common.Errores;

namespace ProyectosExternosApi.Common.Excepciones
{
    /// <summary>404 NO_ENCONTRADO.</summary>
    public class NoEncontradoException : AppException
    {
        public NoEncontradoException(string mensaje)
            : base(CodigosError.NoEncontrado, StatusCodes.Status404NotFound, mensaje)
        {
        }

        public NoEncontradoException(string recurso, object identificador)
            : base(CodigosError.NoEncontrado,
                   StatusCodes.Status404NotFound,
                   $"No se encontró {recurso} con identificador '{identificador}'.")
        {
        }
    }
}
