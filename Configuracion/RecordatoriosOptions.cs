namespace ProyectosExternosApi.Configuracion
{
    public class RecordatoriosOptions
    {
        public const string Seccion = "Recordatorios";

        public bool Habilitado { get; set; } = false;

        public int DiasEntreEnvios { get; set; } = 3;
    }
}
