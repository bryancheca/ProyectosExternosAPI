namespace ProyectosExternosApi.Configuracion
{
    public class FormularioOptions
    {
        public const string Seccion = "Formulario";

        /// <summary>Máximo de sitios de instalación por formulario.</summary>
        public int MaximoSitios { get; set; } = 5;

        /// <summary>Días hábiles antes de la entrega del vehículo en que se cierra la edición.</summary>
        public int DiasHabilesCorte { get; set; } = 5;
    }
}
