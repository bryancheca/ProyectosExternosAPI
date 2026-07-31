# CONTRATO DE IMPLEMENTACIÓN — ProyectosExternosApi (BYD / Formulario de levantamiento técnico)

Este documento es **vinculante**. Si algo aquí contradice tu criterio personal, gana este documento.
Si algo aquí contradice los archivos de metadato de la BDD (`COLUMNAS.txt`, `LLAVES.txt`, `SEMILLA.txt`),
**ganan los archivos de metadato** y lo reportas como riesgo en tu retorno.

## 0. Contexto

- Proyecto: `c:\codigo\ProyectosExternosBYD\ProyectosExternosApi` (.NET 9, `net9.0`, ASP.NET Core Web API).
- SDK instalado: 10.0.201. El target sigue siendo `net9.0`. **No cambies el TargetFramework.**
- Solución: `ProyectosExternosApi.slnx` (formato XML nuevo).
- Paquetes ya presentes: `Microsoft.EntityFrameworkCore.SqlServer` 9.0.14, `Swashbuckle.AspNetCore` 10.2.3.
- BDD: SQL Server `192.168.147.14`, base **EasyProyectosExternos**, esquema **byd**, 40 tablas, ya creada y sembrada.
- Acceso a datos: **EF Core DB-first sin migraciones**. El modelo se mapea a mano con Fluent API.

## 1. Prohibiciones absolutas

1. **NO ejecutes `dotnet build`, `dotnet run`, `dotnet test` ni `dotnet restore`.** Solo escribes archivos.
   Un agente de verificación posterior compila. Si compilas en paralelo, corrompes `obj/`.
2. **NO ejecutes ningún comando SQL contra la base.** Nada de `sqlcmd`, `INSERT`, `ALTER`, `DROP`. La base es
   compartida y contiene datos de prueba de otras personas. Solo lees los archivos de metadato ya extraídos.
3. **NO toques archivos fuera de tu lista asignada.** Otros agentes trabajan en paralelo sobre el mismo proyecto.
   Si crees que necesitas editar un archivo ajeno, **no lo hagas**: repórtalo en `riesgos`.
4. **NO agregues paquetes NuGet** distintos a los que tu tarea indique explícitamente.
5. **NO crees migraciones de EF Core** (`dotnet ef`), ni `DbContext.Database.EnsureCreated()` en producción.
6. **NO renombres ni elimines** nada de lo que ya existe: `Dtos/EstadoReporteDto.cs`,
   `Services/IEstadoReporteService.cs`, `Services/EstadoReporteService.cs`,
   `Controllers/EstadosReporteController.cs`, `Controllers/WeatherForecastController.cs`, `WeatherForecast.cs`.
   El endpoint `GET /api/EstadosReporte` debe seguir funcionando idéntico.

## 2. Fuentes de verdad (en esta carpeta `spec\`)

| Archivo | Contenido | Formato |
|---|---|---|
| `COLUMNAS.txt` | Todas las columnas de las 40 tablas | `tabla\|columna\|tipoSql\|NULL\|NOTNULL\|IDENTITY\|-\|default` |
| `LLAVES.txt` | PK, UQ, IX, FK (con acción de borrado) y CHECK | `PK\|tabla\|nombre\|cols` · `FK\|tabla\|nombre\|colHija\|->\|tablaPadre\|colPadre\|DEL:CASCADE\|NO_ACTION` |
| `SEMILLA.txt` | Datos reales sembrados en los catálogos | `Catalogo\|id\|nombre\|extras` |

**Regla de oro:** cada `HasColumnName` que escribas debe existir literalmente en `COLUMNAS.txt`.
Cada `HasMaxLength` debe coincidir con el tamaño de `COLUMNAS.txt`. Cero improvisación.

## 3. Derivación SQL → C# (determinista, sin excepciones)

### 3.1 Nombre de la propiedad de entidad
PascalCase de **todo** el nombre de la columna, incluido el prefijo, quitando los `_`.
Esta es la convención que ya usa `Entities/EstadoReporte.cs` y no se discute.

```
ere_id                          -> EreId
ere_nombre                      -> EreNombre
sit_tipo_inmueble_otro_texto    -> SitTipoInmuebleOtroTexto
cfi_distancia_estimada_metros   -> CfiDistanciaEstimadaMetros
tin_requiere_autorizacion_copropiedad -> TinRequiereAutorizacionCopropiedad
```

### 3.2 Tipo C#

| Tipo SQL | Tipo C# (NOTNULL) | Tipo C# (NULL) |
|---|---|---|
| `tinyint` | `byte` | `byte?` |
| `smallint` | `short` | `short?` |
| `int` | `int` | `int?` |
| `decimal(p,s)` | `decimal` | `decimal?` |
| `char(1)` | `string` (con `= string.Empty`) | `string?` |
| `nvarchar(n)` | `string` (con `= string.Empty`) | `string?` |
| `nvarchar(MAX)` | `string` (con `= string.Empty`) | `string?` |
| `datetime` | `DateTime` | `DateTime?` |
| `date` | `DateOnly` | `DateOnly?` |
| `time(0)` | `TimeOnly` | `TimeOnly?` |
| `uniqueidentifier` | `Guid` | `Guid?` |

`<Nullable>enable</Nullable>` está activo: todo `string` NOTNULL se inicializa con `= string.Empty`.
**`char(1)` se modela como `string`, nunca como `bool`.** La conversión a `bool` ocurre en el DTO.

### 3.3 Nombre de la clase de entidad y del `DbSet`

Clase = nombre de la tabla sin `tbl_`, **en singular**. `DbSet` = nombre de la tabla sin `tbl_`, tal cual (plural).

| Tabla | Clase de entidad | DbSet |
|---|---|---|
| tbl_Roles | `Rol` | `Roles` |
| tbl_Usuarios | `Usuario` | `Usuarios` |
| tbl_AsesoresComerciales | `AsesorComercial` | `AsesoresComerciales` |
| tbl_Agencias | `Agencia` | `Agencias` |
| tbl_Provincias | `Provincia` | `Provincias` |
| tbl_Ciudades | `Ciudad` | `Ciudades` |
| tbl_TiposDocumentoIdentidad | `TipoDocumentoIdentidad` | `TiposDocumentoIdentidad` |
| tbl_ModelosVehiculo | `ModeloVehiculo` | `ModelosVehiculo` |
| tbl_MarcasCargador | `MarcaCargador` | `MarcasCargador` |
| tbl_PotenciasCargador | `PotenciaCargador` | `PotenciasCargador` |
| tbl_TiposConector | `TipoConector` | `TiposConector` |
| tbl_TiposFase | `TipoFase` | `TiposFase` |
| tbl_TiposCargador | `TipoCargador` | `TiposCargador` |
| tbl_TiposInmueble | `TipoInmueble` | `TiposInmueble` |
| tbl_TiposParqueo | `TipoParqueo` | `TiposParqueo` |
| tbl_EmpresasDistribuidoras | `EmpresaDistribuidora` | `EmpresasDistribuidoras` |
| tbl_TiposFoto | `TipoFoto` | `TiposFoto` |
| tbl_DiasSemana | `DiaSemana` | `DiasSemana` |
| tbl_FranjasHorarias | `FranjaHoraria` | `FranjasHorarias` |
| tbl_DiasFeriados | `DiaFeriado` | `DiasFeriados` |
| tbl_EstadosFormulario | `EstadoFormulario` | `EstadosFormulario` |
| tbl_EstadosReporte | `EstadoReporte` **(YA EXISTE)** | `EstadosReporte` **(YA EXISTE)** |
| tbl_TiposNotificacion | `TipoNotificacion` | `TiposNotificacion` |
| tbl_CanalesNotificacion | `CanalNotificacion` | `CanalesNotificacion` |
| tbl_EstadosNotificacion | `EstadoNotificacion` | `EstadosNotificacion` |
| tbl_TextosLegales | `TextoLegal` | `TextosLegales` |
| tbl_Clientes | `Cliente` | `Clientes` |
| tbl_Vehiculos | `Vehiculo` | `Vehiculos` |
| tbl_Formularios | `Formulario` | `Formularios` |
| tbl_HistorialEstadosFormulario | `HistorialEstadoFormulario` | `HistorialEstadosFormulario` |
| tbl_ReportesDatoIncorrecto | `ReporteDatoIncorrecto` | `ReportesDatoIncorrecto` |
| tbl_SitiosInstalacion | `SitioInstalacion` | `SitiosInstalacion` |
| tbl_CondicionesElectricas | `CondicionesElectricas` | `CondicionesElectricas` |
| tbl_CondicionesFisicas | `CondicionesFisicas` | `CondicionesFisicas` |
| tbl_Fotos | `Foto` | `Fotos` |
| tbl_LogisticaVisita | `LogisticaVisita` | `LogisticaVisita` |
| tbl_DisponibilidadHorario | `DisponibilidadHorario` | `DisponibilidadHorario` |
| tbl_AceptacionesLegales | `AceptacionLegal` | `AceptacionesLegales` |
| tbl_Recordatorios | `Recordatorio` | `Recordatorios` |
| tbl_Notificaciones | `Notificacion` | `Notificaciones` |

## 4. Estructura de archivos y namespaces

```
ProyectosExternosApi/
  Common/
    Banderas.cs                        namespace ProyectosExternosApi.Common
    Errores/ErrorResponse.cs           namespace ProyectosExternosApi.Common.Errores
    Errores/CodigosError.cs
    Excepciones/*.cs                   namespace ProyectosExternosApi.Common.Excepciones
    Json/JsonConfiguracion.cs          namespace ProyectosExternosApi.Common.Json
    Json/DateTimeUtcJsonConverter.cs
    Tiempo/IReloj.cs, RelojSistema.cs, RelojDesplazable.cs, ZonaEcuador.cs
                                       namespace ProyectosExternosApi.Common.Tiempo
    Seguridad/IUsuarioActual.cs, UsuarioActualHeader.cs
                                       namespace ProyectosExternosApi.Common.Seguridad
  Configuracion/*Options.cs            namespace ProyectosExternosApi.Configuracion
  Controllers/*.cs                     namespace ProyectosExternosApi.Controllers
  Data/AppDbContext.cs                 namespace ProyectosExternosApi.Data
  Data/Configurations/*Configuration.cs namespace ProyectosExternosApi.Data.Configurations
  Dtos/*.cs                            namespace ProyectosExternosApi.Dtos          (los existentes)
  Dtos/Catalogos/*.cs                  namespace ProyectosExternosApi.Dtos.Catalogos
  Entities/*.cs                        namespace ProyectosExternosApi.Entities
  Middlewares/*.cs                     namespace ProyectosExternosApi.Middlewares
  Services/*.cs                        namespace ProyectosExternosApi.Services      (los existentes)
  Services/Catalogos/*.cs              namespace ProyectosExternosApi.Services.Catalogos
  Services/Formularios/*.cs            namespace ProyectosExternosApi.Services.Formularios
```

Un archivo por tipo público. Namespace con llaves (estilo del código existente, **no** file-scoped).
`using` ordenados, sin `using` sin usar.

## 5. Configuración EF Core — reglas exactas

Cada entidad tiene su `Data/Configurations/{Clase}Configuration.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data.Configurations
{
    public class ProvinciaConfiguration : IEntityTypeConfiguration<Provincia>
    {
        public void Configure(EntityTypeBuilder<Provincia> builder)
        {
            builder.ToTable("tbl_Provincias", "byd");
            builder.HasKey(e => e.PrvId);

            builder.Property(e => e.PrvId).HasColumnName("prv_id").ValueGeneratedNever();
            builder.Property(e => e.PrvNombre).HasColumnName("prv_nombre").HasMaxLength(60).IsRequired();
            builder.Property(e => e.PrvEstado).HasColumnName("prv_estado").HasMaxLength(1).IsFixedLength().IsRequired();
            builder.Property(e => e.PrvFechaCreacion).HasColumnName("prv_fecha_creacion").HasColumnType("datetime");
            builder.Property(e => e.PrvFechaModificacion).HasColumnName("prv_fecha_modificacion").HasColumnType("datetime");

            builder.HasIndex(e => e.PrvNombre).IsUnique().HasDatabaseName("UQ_Provincias_Nombre");
        }
    }
}
```

Reglas obligatorias:

1. `ToTable("<tabla exacta>", "byd")`.
2. `HasKey` según `PK|` de `LLAVES.txt`.
3. **PK con `IDENTITY` en `COLUMNAS.txt` → `.ValueGeneratedOnAdd()`.
   PK sin `IDENTITY` → `.ValueGeneratedNever()`.** Omitirlo rompe los catálogos cerrados de PK manual.
4. **Toda** propiedad lleva `.HasColumnName("...")` explícito, incluidas las de auditoría.
5. `datetime` → **`.HasColumnType("datetime")` es obligatorio.** Sin esto EF envía `datetime2` y rompe.
   `date` → `.HasColumnType("date")`. `time(0)` → `.HasColumnType("time(0)")`.
6. `decimal(p,s)` → `.HasPrecision(p, s)`.
7. `nvarchar(n)`/`char(n)` → `.HasMaxLength(n)`; `char(1)` añade `.IsFixedLength()`;
   `nvarchar(MAX)` → sin `HasMaxLength`. `NOTNULL` → `.IsRequired()`.
8. **NO declares `HasDefaultValueSql`.** Las fechas de auditoría las asigna la aplicación vía `IReloj`.
9. Índices y únicos: replica los `UQ|` e `IX|` de `LLAVES.txt` con `.HasDatabaseName("<nombre exacto>")`.
   Los `UQ|` van como `.HasIndex(...).IsUnique()`.
10. **NO declares CHECK constraints** (no usamos migraciones). Documenta los valores permitidos en un comentario `//`.
11. Relaciones: solo las de la sección 6. `DEL:CASCADE` en `LLAVES.txt` → `.OnDelete(DeleteBehavior.Cascade)`;
    `DEL:NO_ACTION` → `.OnDelete(DeleteBehavior.Restrict)`. Añade `.HasConstraintName("<nombre FK exacto>")`.
12. **NO configures relación alguna para las columnas de auditoría de usuario**
    (`*_id_usuario_creacion`, `*_id_usuario_modificacion`, `hef_id_usuario`, `rdi_id_usuario_resuelve`).
    Quedan como `int?` escalar sin navegación. Configurarlas genera decenas de relaciones a `Usuario`
    y errores de rutas de cascada múltiples.

## 6. Navegaciones permitidas (lista cerrada)

**Los catálogos NUNCA declaran colecciones.** Solo estas navegaciones existen:

*Catálogos (referencia simple, configurada con `.WithMany()` sin inversa):*
`Ciudad.Provincia` · `EmpresaDistribuidora.Provincia` · `Usuario.Rol` · `AsesorComercial.Usuario`
`TipoCargador.MarcaCargador` · `TipoCargador.PotenciaCargador` · `TipoCargador.TipoFase` · `TipoCargador.TipoConector`

*Dominio:*
- `Cliente.Vehiculos` (colección) ↔ `Vehiculo.Cliente`
- `Vehiculo.ModeloVehiculo`, `.TipoCargador`, `.AsesorVenta` (tipo `AsesorComercial`), `.Agencia` (todas `.WithMany()`)
- `Formulario.Vehiculo`, `.EstadoFormulario`, `.AsesorComercial` (todas `.WithMany()`)
- `Formulario.Sitios` (`ICollection<SitioInstalacion>`) ↔ `SitioInstalacion.Formulario` — **Cascade**
- `Formulario.Historial`, `.Reportes`, `.Disponibilidad`, `.Recordatorios`, `.Notificaciones` (colecciones)
- `Formulario.LogisticaVisita` y `Formulario.AceptacionLegal`: **1:1** con `HasOne/WithOne`, la FK es la PK de la hija
- `SitioInstalacion.TipoInmueble`, `.Provincia`, `.Ciudad` (`.WithMany()`)
- `SitioInstalacion.CondicionesElectricas` y `.CondicionesFisicas`: **1:1**, FK = PK de la hija, **Cascade**
- `SitioInstalacion.Fotos` (colección) ↔ `Foto.SitioInstalacion` — **Cascade**
- `Foto.TipoFoto` · `CondicionesElectricas.EmpresaDistribuidora` · `CondicionesFisicas.TipoParqueo`
- `DisponibilidadHorario.DiaSemana`, `.FranjaHoraria`
- `AceptacionLegal.TextoLegalMetros` y `.TextoLegalDatos` (ambas a `TextoLegal`, `.WithMany()`, Restrict)
- `ReporteDatoIncorrecto.EstadoReporte` · `HistorialEstadoFormulario.EstadoFormulario`
- `Recordatorio.CanalNotificacion`, `.EstadoNotificacion`
- `Notificacion.TipoNotificacion`, `.AsesorComercial`, `.CanalNotificacion`, `.EstadoNotificacion`

Las colecciones se declaran `public ICollection<X> Y { get; set; } = new List<X>();`
Las referencias se declaran `public X? Y { get; set; }` (siempre anulables, aunque la FK sea NOTNULL).

Ejemplo 1:1:
```csharp
builder.HasOne(e => e.SitioInstalacion)
       .WithOne(s => s.CondicionesElectricas)
       .HasForeignKey<CondicionesElectricas>(e => e.CelIdSitioInstalacion)
       .OnDelete(DeleteBehavior.Cascade)
       .HasConstraintName("FK_CondicionesElectricas_SitiosInstalacion");
```

## 7. Política JSON (obligatoria en todo el API)

- `PropertyNamingPolicy = JsonNamingPolicy.CamelCase` y `DictionaryKeyPolicy = JsonNamingPolicy.CamelCase`.
- `PropertyNameCaseInsensitive = false`.
- `DefaultIgnoreCondition = JsonIgnoreCondition.Never` — **jamás se omite un `null`**.
- `Converters`: `JsonStringEnumConverter` (enums como **string**, nunca número) y `DateTimeUtcJsonConverter`.
- **NO** se registran converters para `DateOnly`/`TimeOnly`: .NET 9 ya los serializa nativamente
  como `"2026-09-15"` y `"08:00:00"`.
- `DateTime` sale siempre como ISO 8601 **UTC con sufijo `Z`**. La BDD guarda hora local de Ecuador
  (`GETDATE()`), offset fijo **-05:00**, sin horario de verano.
- Propiedades C# en **PascalCase**; el serializador produce camelCase. `[JsonPropertyName]` solo si el
  camelCase automático no coincide con lo pactado con el frontend.
- Nombre JSON del DTO = camelCase del nombre de la propiedad, **sin el prefijo de la columna**:
  `EreNombre` (entidad) → `Nombre` (DTO) → `"nombre"` (JSON). Es la convención de `Dtos/EstadoReporteDto.cs`.
- Los DTO exponen los enteros de id como `int`, aunque en SQL sean `tinyint`/`smallint`
  (igual que `EstadoReporteDto.Id` que es `int` sobre un `tinyint`).
- `char(1)` `'S'/'N'` y `'A'/'I'` → `bool` en el DTO (`'S'`/`'A'` = `true`). Nunca se expone la letra.
- `decimal`: se serializa como número JSON. Redondeo `MidpointRounding.AwayFromZero` a la escala de la columna
  **antes de persistir**.

## 8. Tipos transversales — contrato de nombres

Estos tipos los crea el agente de Cimientos. **Úsalos con estos nombres exactos**; no crees duplicados.

```csharp
namespace ProyectosExternosApi.Common
    public static class Banderas
        public static bool EsSi(string? valor)              // "S" => true
        public static string ASiNo(bool valor)              // true => "S"
        public static bool? EsSiNulable(string? valor)      // null => null
        public static string? ASiNoNulable(bool? valor)
        public static bool EsActivo(string? valor)          // "A" => true
        public static string AEstado(bool activo)           // true => "A"

namespace ProyectosExternosApi.Common.Errores
    public class ErrorResponse { string TraceId; string Codigo; string Mensaje; List<ErrorDetalle> Detalles; }
    public class ErrorDetalle  { string Campo; string Mensaje; }
    public static class CodigosError
        Validacion = "VALIDACION"; FormularioIncompleto = "FORMULARIO_INCOMPLETO";
        ArchivoInvalido = "ARCHIVO_INVALIDO"; NoEncontrado = "NO_ENCONTRADO";
        FormularioBloqueado = "FORMULARIO_BLOQUEADO"; PlazoEdicionFinalizado = "PLAZO_EDICION_FINALIZADO";
        FormularioNoEditable = "FORMULARIO_NO_EDITABLE"; RecursoDuplicado = "RECURSO_DUPLICADO";
        TipoContenidoNoSoportado = "TIPO_CONTENIDO_NO_SOPORTADO"; ErrorInterno = "ERROR_INTERNO";

namespace ProyectosExternosApi.Common.Excepciones
    public abstract class AppException : Exception          // Codigo, CodigoHttp, Detalles
    public class NoEncontradoException      : AppException  // 404 NO_ENCONTRADO
    public class ValidacionException        : AppException  // 400 VALIDACION (o código dado)
    public class ReglaNegocioException      : AppException  // 409 (código dado)
    public class RecursoDuplicadoException  : AppException  // 409 RECURSO_DUPLICADO
    public class ArchivoInvalidoException   : AppException  // 400 ARCHIVO_INVALIDO

namespace ProyectosExternosApi.Common.Json
    public static class JsonConfiguracion
        public static void Aplicar(JsonSerializerOptions opciones);   // usada por Program.cs y por los tests
        public static JsonSerializerOptions Crear();                  // instancia nueva ya configurada
    public class DateTimeUtcJsonConverter : JsonConverter<DateTime>

namespace ProyectosExternosApi.Common.Tiempo
    public static class ZonaEcuador { public static readonly TimeSpan Offset = TimeSpan.FromHours(-5); }
    public interface IReloj
        DateTimeOffset Ahora { get; }   // instante con offset -05:00
        DateTime AhoraSql   { get; }    // hora local Ecuador, para persistir en columnas datetime
        DateOnly Hoy        { get; }    // fecha local Ecuador
    public class RelojSistema    : IReloj      // sobre TimeProvider
    public class RelojDesplazable: IReloj      // decorador: aplica desplazamiento de días/fecha simulada

namespace ProyectosExternosApi.Common.Seguridad
    public interface IUsuarioActual { int? IdUsuario { get; } string? NombreUsuario { get; } }
    public class UsuarioActualHeader : IUsuarioActual   // lee el header X-Usuario-Id, default 1
```

**Prohibido usar `DateTime.Now`, `DateTime.UtcNow`, `DateTimeOffset.Now` o `DateOnly.FromDateTime(DateTime.Now)`
fuera de `RelojSistema`.** Todo lo demás inyecta `IReloj`.

## 9. Opciones de configuración

`namespace ProyectosExternosApi.Configuracion`, una clase por sección, cada una con
`public const string Seccion = "<nombre>";` y propiedades con valores por defecto sensatos:

| Clase | Sección | Propiedades |
|---|---|---|
| `CorsOptions` | `Cors` | `string[] Origenes` |
| `AlmacenamientoOptions` | `Almacenamiento` | `string RutaRaiz` |
| `FotosOptions` | `Fotos` | `long TamanoMaximoBytes` (1048576), `string[] TiposMimePermitidos` |
| `FormularioOptions` | `Formulario` | `int MaximoSitios` (5), `int DiasHabilesCorte` (5) |
| `CompletitudOptions` | `Completitud` | `string[] ExigirSecciones` (`Electrica`,`Fisica`,`Legal`) |
| `RecordatoriosOptions` | `Recordatorios` | `bool Habilitado` (false), `int DiasEntreEnvios` (3) |
| `CorteEdicionOptions` | `CorteEdicion` | `bool Habilitado` (false) |
| `RelojOptions` | `Reloj` | `bool DesplazamientoPermitido` (false), `int DesplazamientoDias` (0) |
| `NotificacionesOptions` | `Notificaciones` | `string Modo` ("BandejaSalida") |
| `PruebasOptions` | `Pruebas` | `bool ResetHabilitado` (false) |

## 10. Estilo de código

- Español en nombres de negocio, identificadores y mensajes al usuario; comentarios en español y escasos:
  solo donde el *por qué* no sea obvio.
- Servicios: interfaz + implementación en archivos separados. Métodos `async`, sufijo `Async`,
  último parámetro `CancellationToken cancellationToken = default`. Retorno `Task<List<T>>` para listados
  (patrón de `IEstadoReporteService`).
- Consultas de solo lectura: `AsNoTracking()` + proyección manual con `.Select(...)` a DTO.
  **Sin AutoMapper** (no está en el proyecto).
- Controllers: `[ApiController]`, `[Route("api/[controller]")]`, `ActionResult<T>`, inyección por constructor,
  `CancellationToken` como parámetro de acción, `[ProducesResponseType]` en cada acción.
- Logging con `ILogger<T>` nativo y plantillas estructuradas: `_logger.LogInformation("... {Id}", id)`.
  **Nunca** loguees un token completo, contraseñas ni datos personales.
- `Take(1000)` como tope de seguridad en listados de catálogo (patrón existente).

## 11. Alcance de esta ejecución

Solo los bloques 0, 1 y 2 del plan:

- Cimientos: JSON camelCase, CORS, formato de error, opciones, reloj, usuario actual, entidades y mapeos.
- Catálogos: 14 endpoints `GET /api/Catalogos/...` de solo lectura.
- Reglas temporales: `DiasHabilesService` (días hábiles y fecha límite de edición **calculados en C#**,
  respetando `dfe_es_recurrente_anual`) y `EdicionFormularioGuard`.

**Fuera de alcance en esta ejecución:** creación de formularios, sitios, fotos, envío, notificaciones,
jobs, autenticación JWT. No los implementes ni dejes stubs que no compilen.
