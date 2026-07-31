namespace ProyectosExternosApi.Entities
{
    public class Cliente
    {
        public int CliId { get; set; }
        public byte CliIdTipoDocumentoIdentidad { get; set; }
        public string CliNumeroDocumento { get; set; } = string.Empty;
        public string CliNombre { get; set; } = string.Empty;
        public string CliTelefono { get; set; } = string.Empty;
        public string CliCorreoElectronico { get; set; } = string.Empty;
        public string CliEstado { get; set; } = string.Empty;
        public DateTime CliFechaCreacion { get; set; }
        public DateTime? CliFechaModificacion { get; set; }
        public int? CliIdUsuarioCreacion { get; set; }
        public int? CliIdUsuarioModificacion { get; set; }

        public ICollection<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
    }
}
