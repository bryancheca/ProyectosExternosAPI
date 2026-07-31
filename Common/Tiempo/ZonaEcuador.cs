namespace ProyectosExternosApi.Common.Tiempo
{
    /// <summary>
    /// Ecuador continental usa UTC-05:00 fijo, sin horario de verano, así que basta un offset constante
    /// y no hace falta resolver una zona del sistema operativo (cuyo id difiere entre Windows y Linux).
    /// </summary>
    public static class ZonaEcuador
    {
        public static readonly TimeSpan Offset = TimeSpan.FromHours(-5);
    }
}
