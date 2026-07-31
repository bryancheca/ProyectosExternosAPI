namespace ProyectosExternosApi.Entities
{
    public class Ciudad
    {
        public short CiuId { get; set; }
        public byte CiuIdProvincia { get; set; }
        public string CiuNombre { get; set; } = string.Empty;
        public string CiuEstado { get; set; } = string.Empty;
        public DateTime CiuFechaCreacion { get; set; }
        public DateTime? CiuFechaModificacion { get; set; }
        public int? CiuIdUsuarioCreacion { get; set; }
        public int? CiuIdUsuarioModificacion { get; set; }

        public Provincia? Provincia { get; set; }
    }
}
