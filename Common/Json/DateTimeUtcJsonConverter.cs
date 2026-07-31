using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using ProyectosExternosApi.Common.Tiempo;

namespace ProyectosExternosApi.Common.Json
{
    /// <summary>
    /// Las columnas datetime de la base guardan hora local de Ecuador (GETDATE(), offset fijo -05:00),
    /// pero el API siempre publica y recibe instantes en UTC con sufijo Z.
    /// Se escribe sin milisegundos porque datetime de SQL Server tiene precisión de 3.33 ms
    /// y una fracción serializada no sobrevive el viaje de ida y vuelta.
    /// </summary>
    public class DateTimeUtcJsonConverter : JsonConverter<DateTime>
    {
        private const string FormatoSalida = "yyyy-MM-dd'T'HH:mm:ss'Z'";

        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException("Se esperaba una fecha ISO 8601 en formato de texto.");
            }

            string? texto = reader.GetString();
            if (string.IsNullOrWhiteSpace(texto))
            {
                throw new JsonException("Se esperaba una fecha ISO 8601 y se recibió un texto vacío.");
            }

            if (!DateTime.TryParse(
                    texto,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out DateTime valor))
            {
                throw new JsonException($"El valor '{texto}' no es una fecha ISO 8601 válida.");
            }

            // Sin Z ni offset explícito ya viene expresado en hora local de Ecuador.
            if (valor.Kind == DateTimeKind.Unspecified)
            {
                return valor;
            }

            DateTime utc = valor.ToUniversalTime();
            return DateTime.SpecifyKind(utc.Add(ZonaEcuador.Offset), DateTimeKind.Unspecified);
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            DateTime utc;
            switch (value.Kind)
            {
                case DateTimeKind.Utc:
                    utc = value;
                    break;
                case DateTimeKind.Local:
                    utc = value.ToUniversalTime();
                    break;
                default:
                    // Lo habitual: valor leído de una columna datetime, es decir hora local de Ecuador.
                    utc = DateTime.SpecifyKind(value.Subtract(ZonaEcuador.Offset), DateTimeKind.Utc);
                    break;
            }

            writer.WriteStringValue(utc.ToString(FormatoSalida, CultureInfo.InvariantCulture));
        }
    }
}
