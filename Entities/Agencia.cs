namespace ProyectosExternosApi.Entities
{
    public class Agencia
    {
        public short AgcId { get; set; }
        public string AgcNombre { get; set; } = string.Empty;
        public string AgcEstado { get; set; } = string.Empty;
        public DateTime AgcFechaCreacion { get; set; }
        public DateTime? AgcFechaModificacion { get; set; }
        public int? AgcIdUsuarioCreacion { get; set; }
        public int? AgcIdUsuarioModificacion { get; set; }
    }
}
