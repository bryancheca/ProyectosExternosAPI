namespace ProyectosExternosApi.Entities
{
    public class ModeloVehiculo
    {
        public short MveId { get; set; }
        public string MveNombre { get; set; } = string.Empty;
        public string? MveSegmento { get; set; }
        // Valores permitidos por CK_ModelosVehiculo_TipoPropulsion: 'BEV', 'PHEV'.
        public string MveTipoPropulsion { get; set; } = string.Empty;
        // Valores permitidos por CK_ModelosVehiculo_Estado: 'A' (activo), 'I' (inactivo).
        public string MveEstado { get; set; } = string.Empty;
        public DateTime MveFechaCreacion { get; set; }
        public DateTime? MveFechaModificacion { get; set; }
        public int? MveIdUsuarioCreacion { get; set; }
        public int? MveIdUsuarioModificacion { get; set; }
    }
}
