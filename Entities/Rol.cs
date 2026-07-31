namespace ProyectosExternosApi.Entities
{
    public class Rol
    {
        public byte RolId { get; set; }
        public string RolNombre { get; set; } = string.Empty;
        public DateTime RolFechaCreacion { get; set; }
        public DateTime? RolFechaModificacion { get; set; }
    }
}
