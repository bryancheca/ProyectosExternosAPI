namespace ProyectosExternosApi.Entities
{
    public class EstadoReporte
    {
        public byte EreId { get; set; }
        public string EreNombre { get; set; } = string.Empty;
        public DateTime EreFechaCreacion { get; set; }
        public DateTime? EreFechaModificacion { get; set; }
    }
}
