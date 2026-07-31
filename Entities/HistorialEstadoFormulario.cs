namespace ProyectosExternosApi.Entities
{
    public class HistorialEstadoFormulario
    {
        public int HefId { get; set; }
        public int HefIdFormulario { get; set; }
        public byte HefIdEstadoFormulario { get; set; }
        public DateTime HefFechaCambio { get; set; }
        public int? HefIdUsuario { get; set; }
        public string? HefObservacion { get; set; }

        public Formulario? Formulario { get; set; }
        public EstadoFormulario? EstadoFormulario { get; set; }
    }
}
