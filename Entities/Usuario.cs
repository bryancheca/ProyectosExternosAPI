namespace ProyectosExternosApi.Entities
{
    public class Usuario
    {
        public int UsrId { get; set; }
        public byte UsrIdRol { get; set; }
        public string UsrNombreUsuario { get; set; } = string.Empty;
        public string UsrCorreoElectronico { get; set; } = string.Empty;
        public string UsrPasswordHash { get; set; } = string.Empty;
        public string UsrEstado { get; set; } = string.Empty;
        public DateTime UsrFechaCreacion { get; set; }
        public DateTime? UsrFechaModificacion { get; set; }
        // Auditoría: escalares sin navegación aunque la BDD tenga FK a tbl_Usuarios.
        public int? UsrIdUsuarioCreacion { get; set; }
        public int? UsrIdUsuarioModificacion { get; set; }

        public Rol? Rol { get; set; }
    }
}
