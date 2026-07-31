namespace ProyectosExternosApi.Entities
{
    public class EstadoNotificacion
    {
        public byte EnoId { get; set; }
        public string EnoNombre { get; set; } = string.Empty;
        public DateTime EnoFechaCreacion { get; set; }
        public DateTime? EnoFechaModificacion { get; set; }
    }
}
