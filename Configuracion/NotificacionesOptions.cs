namespace ProyectosExternosApi.Configuracion
{
    public class NotificacionesOptions
    {
        public const string Seccion = "Notificaciones";

        /// <summary>Modo de envío. "BandejaSalida" solo registra la notificación en la base.</summary>
        public string Modo { get; set; } = "BandejaSalida";
    }
}
