namespace ProyectosExternosApi.Common.Errores
{
    /// <summary>
    /// Cuerpo único de error del API. Se serializa en camelCase.
    /// </summary>
    public class ErrorResponse
    {
        public string TraceId { get; set; } = string.Empty;

        public string Codigo { get; set; } = string.Empty;

        public string Mensaje { get; set; } = string.Empty;

        public List<ErrorDetalle> Detalles { get; set; } = new List<ErrorDetalle>();
    }

    public class ErrorDetalle
    {
        public ErrorDetalle()
        {
        }

        public ErrorDetalle(string campo, string mensaje)
        {
            Campo = campo;
            Mensaje = mensaje;
        }

        public string Campo { get; set; } = string.Empty;

        public string Mensaje { get; set; } = string.Empty;
    }
}
