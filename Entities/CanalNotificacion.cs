namespace ProyectosExternosApi.Entities
{
    public class CanalNotificacion
    {
        public byte CnoId { get; set; }
        public string CnoNombre { get; set; } = string.Empty;
        public DateTime CnoFechaCreacion { get; set; }
        public DateTime? CnoFechaModificacion { get; set; }
    }
}
