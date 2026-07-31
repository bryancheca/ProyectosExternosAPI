namespace ProyectosExternosApi.Entities
{
    public class TipoInmueble
    {
        public byte TinId { get; set; }
        public string TinNombre { get; set; } = string.Empty;
        public string TinRequiereAutorizacionCopropiedad { get; set; } = string.Empty;
        public string TinPermiteTextoLibre { get; set; } = string.Empty;
        public DateTime TinFechaCreacion { get; set; }
        public DateTime? TinFechaModificacion { get; set; }
    }
}
