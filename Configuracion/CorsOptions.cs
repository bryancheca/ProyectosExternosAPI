namespace ProyectosExternosApi.Configuracion
{
    public class CorsOptions
    {
        public const string Seccion = "Cors";

        /// <summary>Orígenes permitidos. Vacío = no se habilita ningún origen cruzado.</summary>
        public string[] Origenes { get; set; } = Array.Empty<string>();
    }
}
