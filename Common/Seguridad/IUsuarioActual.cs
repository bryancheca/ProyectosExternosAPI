namespace ProyectosExternosApi.Common.Seguridad
{
    /// <summary>
    /// Usuario que ejecuta la solicitud. Alimenta las columnas de auditoría *_id_usuario_creacion
    /// y *_id_usuario_modificacion. Mientras no exista autenticación JWT se resuelve por cabecera.
    /// </summary>
    public interface IUsuarioActual
    {
        int? IdUsuario { get; }

        string? NombreUsuario { get; }
    }
}
