namespace ProyectosExternosApi.Common
{
    /// <summary>
    /// Traduce las banderas char(1) de la base ('S'/'N' y 'A'/'I') a bool y viceversa.
    /// Las columnas nunca se exponen como letra en los DTO.
    /// </summary>
    public static class Banderas
    {
        public const string Si = "S";
        public const string No = "N";
        public const string Activo = "A";
        public const string Inactivo = "I";

        public static bool EsSi(string? valor)
        {
            return valor != null && string.Equals(valor.Trim(), Si, StringComparison.OrdinalIgnoreCase);
        }

        public static string ASiNo(bool valor)
        {
            return valor ? Si : No;
        }

        public static bool? EsSiNulable(string? valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                return null;
            }

            return EsSi(valor);
        }

        public static string? ASiNoNulable(bool? valor)
        {
            if (!valor.HasValue)
            {
                return null;
            }

            return ASiNo(valor.Value);
        }

        public static bool EsActivo(string? valor)
        {
            return valor != null && string.Equals(valor.Trim(), Activo, StringComparison.OrdinalIgnoreCase);
        }

        public static string AEstado(bool activo)
        {
            return activo ? Activo : Inactivo;
        }
    }
}
