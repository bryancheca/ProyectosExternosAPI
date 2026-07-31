namespace ProyectosExternosApi.Entities
{
    public class TipoFase
    {
        public byte TfaId { get; set; }
        public string TfaNombre { get; set; } = string.Empty;
        public DateTime TfaFechaCreacion { get; set; }
        public DateTime? TfaFechaModificacion { get; set; }
    }
}
