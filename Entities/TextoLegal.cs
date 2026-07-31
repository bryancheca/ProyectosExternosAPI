namespace ProyectosExternosApi.Entities
{
    public class TextoLegal
    {
        public short TleId { get; set; }
        public string TleTipoTexto { get; set; } = string.Empty;
        public int TleVersion { get; set; }
        public string TleContenido { get; set; } = string.Empty;
        public DateOnly TleFechaVigenciaDesde { get; set; }
        public string TleEstado { get; set; } = string.Empty;
        public DateTime TleFechaCreacion { get; set; }
        public DateTime? TleFechaModificacion { get; set; }
        public int? TleIdUsuarioCreacion { get; set; }
        public int? TleIdUsuarioModificacion { get; set; }
    }
}
