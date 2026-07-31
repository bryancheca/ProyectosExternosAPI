namespace ProyectosExternosApi.Configuracion
{
    public class CompletitudOptions
    {
        public const string Seccion = "Completitud";

        /// <summary>Secciones exigidas para considerar completo un formulario (valores de tfo_seccion_asociada).</summary>
        public string[] ExigirSecciones { get; set; } = new[] { "Electrica", "Fisica", "Legal" };
    }
}
