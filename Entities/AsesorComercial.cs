namespace ProyectosExternosApi.Entities
{
    public class AsesorComercial
    {
        public int AseId { get; set; }
        public int? AseIdUsuario { get; set; }
        public string AseNombre { get; set; } = string.Empty;
        public string AseCorreoElectronico { get; set; } = string.Empty;
        public string AseTelefono { get; set; } = string.Empty;
        public string AseEstado { get; set; } = string.Empty;
        public DateTime AseFechaCreacion { get; set; }
        public DateTime? AseFechaModificacion { get; set; }
        public int? AseIdUsuarioCreacion { get; set; }
        public int? AseIdUsuarioModificacion { get; set; }

        public Usuario? Usuario { get; set; }
    }
}
