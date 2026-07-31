namespace ProyectosExternosApi.Configuracion
{
    public class RelojOptions
    {
        public const string Seccion = "Reloj";

        /// <summary>Habilita el desplazamiento del reloj. Debe permanecer en false en producción.</summary>
        public bool DesplazamientoPermitido { get; set; } = false;

        /// <summary>Días que se suman al reloj real cuando no se envía la cabecera X-Fecha-Simulada.</summary>
        public int DesplazamientoDias { get; set; } = 0;
    }
}
