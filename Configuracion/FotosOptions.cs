namespace ProyectosExternosApi.Configuracion
{
    public class FotosOptions
    {
        public const string Seccion = "Fotos";

        /// <summary>Tamaño máximo por archivo: 1 MB.</summary>
        public long TamanoMaximoBytes { get; set; } = 1048576;

        public string[] TiposMimePermitidos { get; set; } = new[] { "image/jpeg", "image/png" };
    }
}
