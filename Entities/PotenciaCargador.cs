namespace ProyectosExternosApi.Entities
{
    public class PotenciaCargador
    {
        public byte PcaId { get; set; }
        public decimal PcaValorKw { get; set; }
        public string PcaDescripcion { get; set; } = string.Empty;
        public DateTime PcaFechaCreacion { get; set; }
        public DateTime? PcaFechaModificacion { get; set; }
        public int? PcaIdUsuarioCreacion { get; set; }
        public int? PcaIdUsuarioModificacion { get; set; }
    }
}
