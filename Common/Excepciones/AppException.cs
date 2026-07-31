using ProyectosExternosApi.Common.Errores;

namespace ProyectosExternosApi.Common.Excepciones
{
    /// <summary>
    /// Base de todas las excepciones controladas del API. El middleware las traduce
    /// a <see cref="ErrorResponse"/> usando <see cref="Codigo"/> y <see cref="CodigoHttp"/>.
    /// </summary>
    public abstract class AppException : Exception
    {
        protected AppException(string codigo, int codigoHttp, string mensaje)
            : this(codigo, codigoHttp, mensaje, null)
        {
        }

        protected AppException(string codigo, int codigoHttp, string mensaje, IEnumerable<ErrorDetalle>? detalles)
            : base(mensaje)
        {
            Codigo = codigo;
            CodigoHttp = codigoHttp;
            Detalles = detalles == null
                ? Array.Empty<ErrorDetalle>()
                : new List<ErrorDetalle>(detalles);
        }

        public string Codigo { get; }

        public int CodigoHttp { get; }

        public IReadOnlyList<ErrorDetalle> Detalles { get; }
    }
}
