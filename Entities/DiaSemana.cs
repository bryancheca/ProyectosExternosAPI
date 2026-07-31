namespace ProyectosExternosApi.Entities
{
    public class DiaSemana
    {
        public byte DseId { get; set; }
        public string DseNombre { get; set; } = string.Empty;
        public DateTime DseFechaCreacion { get; set; }
        public DateTime? DseFechaModificacion { get; set; }
    }
}
