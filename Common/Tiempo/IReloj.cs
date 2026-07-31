namespace ProyectosExternosApi.Common.Tiempo
{
    /// <summary>
    /// Única fuente de tiempo del API. Está prohibido usar DateTime.Now / DateTime.UtcNow fuera de RelojSistema.
    /// </summary>
    public interface IReloj
    {
        /// <summary>Instante actual con offset -05:00.</summary>
        DateTimeOffset Ahora { get; }

        /// <summary>Hora local de Ecuador, lista para persistir en columnas datetime.</summary>
        DateTime AhoraSql { get; }

        /// <summary>Fecha local de Ecuador.</summary>
        DateOnly Hoy { get; }
    }
}
