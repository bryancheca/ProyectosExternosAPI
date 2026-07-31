namespace ProyectosExternosApi.Entities
{
    public class MarcaCargador
    {
        public short McaId { get; set; }
        public string McaNombre { get; set; } = string.Empty;
        // Valores permitidos por CK_MarcasCargador_Estado: 'A' (activo), 'I' (inactivo).
        public string McaEstado { get; set; } = string.Empty;
        public DateTime McaFechaCreacion { get; set; }
        public DateTime? McaFechaModificacion { get; set; }
        public int? McaIdUsuarioCreacion { get; set; }
        public int? McaIdUsuarioModificacion { get; set; }
    }
}
