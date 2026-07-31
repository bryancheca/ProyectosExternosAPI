namespace ProyectosExternosApi.Entities
{
    public class EmpresaDistribuidora
    {
        public short EdiId { get; set; }
        public string EdiNombre { get; set; } = string.Empty;
        public byte EdiIdProvincia { get; set; }
        public string EdiEstado { get; set; } = string.Empty;
        public DateTime EdiFechaCreacion { get; set; }
        public DateTime? EdiFechaModificacion { get; set; }
        public int? EdiIdUsuarioCreacion { get; set; }
        public int? EdiIdUsuarioModificacion { get; set; }

        public Provincia? Provincia { get; set; }
    }
}
