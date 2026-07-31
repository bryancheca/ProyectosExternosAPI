using System.Text.Json;
using System.Text.Json.Serialization;

namespace ProyectosExternosApi.Common.Json
{
    /// <summary>
    /// Política JSON única del API: camelCase, nulls siempre presentes, enums como texto
    /// y DateTime en UTC con sufijo Z. La usan Program.cs, el middleware de errores y las pruebas.
    /// </summary>
    public static class JsonConfiguracion
    {
        public static void Aplicar(JsonSerializerOptions opciones)
        {
            ArgumentNullException.ThrowIfNull(opciones);

            opciones.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            opciones.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
            opciones.PropertyNameCaseInsensitive = false;
            opciones.DefaultIgnoreCondition = JsonIgnoreCondition.Never;

            // namingPolicy null: los enums viajan con su nombre literal PascalCase, igual que en SQL
            // ("Electrica", "MetrosAdicionales", "BEV").
            AgregarConverterSiFalta<JsonStringEnumConverter>(
                opciones,
                () => new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: true));

            AgregarConverterSiFalta<DateTimeUtcJsonConverter>(
                opciones,
                () => new DateTimeUtcJsonConverter());
        }

        public static JsonSerializerOptions Crear()
        {
            var opciones = new JsonSerializerOptions();
            Aplicar(opciones);
            return opciones;
        }

        // Aplicar puede invocarse más de una vez sobre las mismas opciones (AddControllers + AddJsonOptions),
        // así que nunca se duplica un converter.
        private static void AgregarConverterSiFalta<TConverter>(
            JsonSerializerOptions opciones,
            Func<JsonConverter> fabrica)
            where TConverter : JsonConverter
        {
            foreach (JsonConverter converter in opciones.Converters)
            {
                if (converter is TConverter)
                {
                    return;
                }
            }

            opciones.Converters.Add(fabrica());
        }
    }
}
