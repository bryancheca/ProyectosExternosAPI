namespace ProyectosExternosApi.Entities
{
    public class TipoFoto
    {
        public byte TfoId { get; set; }
        public string TfoNombre { get; set; } = string.Empty;
        public string TfoSeccionAsociada { get; set; } = string.Empty;
        public byte TfoCantidadMaxima { get; set; }
        public string TfoObligatoria { get; set; } = string.Empty;
        public DateTime TfoFechaCreacion { get; set; }
        public DateTime? TfoFechaModificacion { get; set; }
    }
}
