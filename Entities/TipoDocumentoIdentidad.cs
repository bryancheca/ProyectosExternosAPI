namespace ProyectosExternosApi.Entities
{
    public class TipoDocumentoIdentidad
    {
        public byte TdiId { get; set; }
        public string TdiNombre { get; set; } = string.Empty;
        public DateTime TdiFechaCreacion { get; set; }
        public DateTime? TdiFechaModificacion { get; set; }
    }
}
