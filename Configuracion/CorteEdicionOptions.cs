namespace ProyectosExternosApi.Configuracion
{
    public class CorteEdicionOptions
    {
        public const string Seccion = "CorteEdicion";

        /// <summary>Cuando está en false no se aplica el corte por fecha límite de edición.</summary>
        public bool Habilitado { get; set; } = false;
    }
}
