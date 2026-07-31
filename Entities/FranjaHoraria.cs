namespace ProyectosExternosApi.Entities
{
    public class FranjaHoraria
    {
        public byte FhoId { get; set; }
        public string FhoNombre { get; set; } = string.Empty;
        public TimeOnly FhoHoraInicio { get; set; }
        public TimeOnly FhoHoraFin { get; set; }
        public DateTime FhoFechaCreacion { get; set; }
        public DateTime? FhoFechaModificacion { get; set; }
    }
}
