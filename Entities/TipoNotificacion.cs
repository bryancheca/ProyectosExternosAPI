namespace ProyectosExternosApi.Entities
{
    public class TipoNotificacion
    {
        public byte TnoId { get; set; }
        public string TnoNombre { get; set; } = string.Empty;
        public DateTime TnoFechaCreacion { get; set; }
        public DateTime? TnoFechaModificacion { get; set; }
    }
}
