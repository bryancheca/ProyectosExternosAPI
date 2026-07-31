namespace ProyectosExternosApi.Entities
{
    public class ReporteDatoIncorrecto
    {
        public int RdiId { get; set; }
        public int RdiIdFormulario { get; set; }
        public string RdiDescripcion { get; set; } = string.Empty;
        public byte RdiIdEstadoReporte { get; set; }
        public DateTime RdiFechaReporte { get; set; }
        public DateTime? RdiFechaResolucion { get; set; }
        public int? RdiIdUsuarioResuelve { get; set; }

        public Formulario? Formulario { get; set; }
        public EstadoReporte? EstadoReporte { get; set; }
    }
}
