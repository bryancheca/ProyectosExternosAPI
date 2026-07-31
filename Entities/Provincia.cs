namespace ProyectosExternosApi.Entities
{
    public class Provincia
    {
        public byte PrvId { get; set; }
        public string PrvNombre { get; set; } = string.Empty;
        public string PrvEstado { get; set; } = string.Empty;
        public DateTime PrvFechaCreacion { get; set; }
        public DateTime? PrvFechaModificacion { get; set; }
    }
}
