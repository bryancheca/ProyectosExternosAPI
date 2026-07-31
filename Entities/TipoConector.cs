namespace ProyectosExternosApi.Entities
{
    public class TipoConector
    {
        public byte TcnId { get; set; }
        public string TcnNombre { get; set; } = string.Empty;
        public DateTime TcnFechaCreacion { get; set; }
        public DateTime? TcnFechaModificacion { get; set; }
    }
}
