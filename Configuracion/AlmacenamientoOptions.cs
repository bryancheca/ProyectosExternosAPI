namespace ProyectosExternosApi.Configuracion
{
    public class AlmacenamientoOptions
    {
        public const string Seccion = "Almacenamiento";

        /// <summary>Carpeta raíz donde se guardan los archivos subidos (fotos y adjuntos).</summary>
        public string RutaRaiz { get; set; } = "Almacenamiento";
    }
}
