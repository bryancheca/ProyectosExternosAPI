namespace ProyectosExternosApi.Entities
{
    public class TipoParqueo
    {
        public byte TpqId { get; set; }
        public string TpqNombre { get; set; } = string.Empty;
        public DateTime TpqFechaCreacion { get; set; }
        public DateTime? TpqFechaModificacion { get; set; }
    }
}
