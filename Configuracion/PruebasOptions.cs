namespace ProyectosExternosApi.Configuracion
{
    public class PruebasOptions
    {
        public const string Seccion = "Pruebas";

        /// <summary>Habilita los endpoints de reinicio de datos de prueba. Siempre false en producción.</summary>
        public bool ResetHabilitado { get; set; } = false;
    }
}
