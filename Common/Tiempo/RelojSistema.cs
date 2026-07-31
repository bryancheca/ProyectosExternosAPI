namespace ProyectosExternosApi.Common.Tiempo
{
    /// <summary>
    /// Reloj real, sobre <see cref="TimeProvider"/> para poder sustituirlo en pruebas.
    /// </summary>
    public class RelojSistema : IReloj
    {
        private readonly TimeProvider _proveedorTiempo;

        /// <summary>Respaldo por si el contenedor no tiene registrado TimeProvider.</summary>
        public RelojSistema()
            : this(TimeProvider.System)
        {
        }

        public RelojSistema(TimeProvider proveedorTiempo)
        {
            _proveedorTiempo = proveedorTiempo;
        }

        public DateTimeOffset Ahora => _proveedorTiempo.GetUtcNow().ToOffset(ZonaEcuador.Offset);

        public DateTime AhoraSql => Ahora.DateTime;

        public DateOnly Hoy => DateOnly.FromDateTime(Ahora.DateTime);
    }
}
