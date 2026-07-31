namespace ProyectosExternosApi.Entities
{
    public class TipoCargador
    {
        public short TcaId { get; set; }
        public short TcaIdMarcaCargador { get; set; }
        public byte TcaIdPotenciaCargador { get; set; }
        public byte TcaIdTipoFase { get; set; }
        public byte TcaIdTipoConector { get; set; }
        public string TcaModelo { get; set; } = string.Empty;
        // Valores permitidos por CK_TiposCargador_Estado: 'A' (activo), 'I' (inactivo).
        public string TcaEstado { get; set; } = string.Empty;
        public DateTime TcaFechaCreacion { get; set; }
        public DateTime? TcaFechaModificacion { get; set; }
        public int? TcaIdUsuarioCreacion { get; set; }
        public int? TcaIdUsuarioModificacion { get; set; }

        public MarcaCargador? MarcaCargador { get; set; }
        public PotenciaCargador? PotenciaCargador { get; set; }
        public TipoFase? TipoFase { get; set; }
        public TipoConector? TipoConector { get; set; }
    }
}
