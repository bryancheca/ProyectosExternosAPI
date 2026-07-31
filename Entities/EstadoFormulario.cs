namespace ProyectosExternosApi.Entities
{
    public class EstadoFormulario
    {
        public byte EfoId { get; set; }
        public string EfoNombre { get; set; } = string.Empty;
        public byte EfoOrden { get; set; }
        public string EfoEditable { get; set; } = string.Empty;
        public string EfoFinal { get; set; } = string.Empty;
        public DateTime EfoFechaCreacion { get; set; }
        public DateTime? EfoFechaModificacion { get; set; }
    }
}
