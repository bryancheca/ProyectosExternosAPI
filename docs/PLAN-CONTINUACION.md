# Plan de continuación — Backend BYD (Formulario de levantamiento técnico)

> **Para el modelo/desarrollador que retoma este trabajo.** Este documento es autosuficiente: no necesitas
> la conversación previa. Última verificación contra disco y contra la base de datos: **2026-07-31**.

---

## 1. Cómo usar este documento

1. Lee **`docs/CONVENCIONES.md`** completo antes de escribir una línea. Es el contrato vinculante
   (nombres, tipos, reglas de mapeo EF, política JSON, prohibiciones).
2. Usa como fuente de verdad del modelo de datos los tres volcados **reales** de la base:
   - `docs/COLUMNAS.txt` — 275 columnas de las 40 tablas: `tabla|columna|tipoSql|NULL o NOTNULL|IDENTITY o -|default`
   - `docs/LLAVES.txt` — `PK|`, `UQ|`, `IX|`, `FK|` (con `DEL:CASCADE` / `DEL:NO_ACTION`) y `CK|`
   - `docs/SEMILLA.txt` — datos reales sembrados en los catálogos
   No transcribas el script DDL: estos archivos se extrajeron de la base viva y son lo que EF debe reflejar.
3. Trabaja las tareas de la **sección 4** en orden. Cada una tiene su criterio de aceptación.
4. Verifica con los comandos de la **sección 5** antes de declarar algo terminado.

**Regla de oro:** si tu criterio contradice `CONVENCIONES.md`, gana `CONVENCIONES.md`.
Si `CONVENCIONES.md` contradice los volcados de la base, ganan los volcados.

---

## 2. Estado verificado

### 2.1 Entorno (comprobado, no asumido)

| Ítem | Estado |
|---|---|
| SDK .NET | 10.0.201 instalado; el proyecto apunta a `net9.0` — **no cambiar el TargetFramework** |
| Paquetes | `Microsoft.EntityFrameworkCore.SqlServer` 9.0.14, `Swashbuckle.AspNetCore` 10.2.3 |
| NuGet | Con salida a internet: restauran xUnit, `EntityFrameworkCore.InMemory`, `Extensions.TimeProvider.Testing` |
| Base de datos | `192.168.147.14`, base **EasyProyectosExternos**, esquema `byd`, **40 tablas** + 2 funciones, alcanzable en el puerto 1433 |
| Cadena de conexión | En **User Secrets** (`UserSecretsId 1bb9c9db-dc11-4091-b705-f07782fee716`). `appsettings.json` tiene la clave presente pero **vacía**. En servidor: variable de entorno `ConnectionStrings__DefaultConnection` |
| `sqlcmd` | Disponible en `C:\Program Files\Microsoft SQL Server\Client SDK\ODBC\170\Tools\Binn\SQLCMD.EXE` |
| Solución | `ProyectosExternosApi.slnx` (formato XML nuevo, un solo `<Project Path="...">`) |
| Git | El directorio **no** es un repositorio git desde la vista de esta herramienta; no hay branch ni commits que gestionar aquí |

Datos sembrados relevantes: 24 provincias, 22 ciudades, 5 estados de formulario, 6 tipos de foto,
4 tipos de inmueble, **11 feriados solo de 2026**, **1 usuario** (`usr_id = 1`, `mfernandez`, rol 2 =
AsesorComercial), 1 asesor comercial, 1 cliente, 1 vehículo y **1 formulario demo**
(`frm_token = DEEC1FE6-E3F5-4EBB-B4CA-3F324DA9E8F0`, estado 2 = En Progreso).

### 2.2 Compilación: **ROJA**

```
dotnet build  ->  26 errores, todos CS0246 ("el tipo o el nombre del espacio de nombres no se encontró")
```

Los 26 errores se reducen a **7 tipos que faltan**: `DiaFeriado`, `Foto`, `LogisticaVisita`,
`DisponibilidadHorario`, `AceptacionLegal`, `Recordatorio`, `Notificacion`.

⚠️ **Aviso importante:** cuando crees esas 7 entidades, **aparecerán errores nuevos**. `Program.cs`
líneas 202–204 ya registra `ICatalogoService`, `IDiasHabilesService` e `IEdicionFormularioGuard`,
y esos tipos todavía no existen. El compilador aún no los reporta porque se detiene antes; no te
sorprendas ni pienses que rompiste algo.

### 2.3 Lo que YA está hecho y no hay que rehacer

**Cimientos — completos y con buena hechura:**

| Archivo | Contenido |
|---|---|
| `Program.cs` | camelCase explícito (`JsonConfiguracion.Aplicar`), `InvalidModelStateResponseFactory` que devuelve `ErrorResponse`, Swagger si `!IsProduction()`, `UseHttpsRedirection` **solo** en producción, CORS `PoliticaAngular`, las 10 opciones con `ValidateOnStart`, `IReloj` decorado con `RelojDesplazable` fuera de producción, validación de la cadena de conexión con mensaje accionable |
| `Common/Json/` | `JsonConfiguracion` (camelCase, `IgnoreCondition.Never`, `PropertyNameCaseInsensitive = false`, enums como string) y `DateTimeUtcJsonConverter` (Ecuador −05:00 → `Z`, sin milisegundos) |
| `Common/Errores/` | `ErrorResponse`, `ErrorDetalle`, `CodigosError` con las 10 constantes |
| `Common/Excepciones/` | `AppException` + `NoEncontradoException`, `ValidacionException`, `ReglaNegocioException`, `RecursoDuplicadoException`, `ArchivoInvalidoException` |
| `Common/Tiempo/` | `IReloj`, `RelojSistema`, `RelojDesplazable` (header `X-Fecha-Simulada`), `ZonaEcuador` |
| `Common/Seguridad/` | `IUsuarioActual`, `UsuarioActualHeader` (header `X-Usuario-Id`, default 1) |
| `Common/Banderas.cs` | `EsSi`/`ASiNo`/`EsActivo`/`AEstado` y variantes anulables |
| `Configuracion/` | Las 10 clases de opciones con su `const string Seccion` |
| `Middlewares/ExceptionHandlingMiddleware.cs` | Extendido: mapea `AppException` a su código HTTP, 499 en cancelación, 500 genérico sin filtrar el mensaje interno, serializa en camelCase |
| `appsettings.json` / `.Development.json` / `.Testing.json` | Configuración por ambiente; sin credenciales |
| `Properties/launchSettings.json` | Perfil extra `http-testing` (`ASPNETCORE_ENVIRONMENT=Testing`, puerto 5009) |
| `Data/AppDbContext.cs` | Los 40 `DbSet` declarados + `ApplyConfigurationsFromAssembly`; el mapeo inline de `EstadoReporte` salió de aquí |

**Entidades: 33 de 40.** **Configuraciones EF: 22 de 40.**

La hechura de lo escrito es correcta. Ejemplo real de `Data/Configurations/TipoFaseConfiguration.cs`,
que es el patrón a replicar:

```csharp
builder.ToTable("tbl_TiposFase", "byd");
builder.HasKey(e => e.TfaId);

// tfa_id es tinyint sin IDENTITY: catálogo cerrado de PK manual.
builder.Property(e => e.TfaId).HasColumnName("tfa_id").ValueGeneratedNever();
builder.Property(e => e.TfaNombre).HasColumnName("tfa_nombre").HasMaxLength(20).IsRequired();
builder.Property(e => e.TfaFechaCreacion).HasColumnName("tfa_fecha_creacion").HasColumnType("datetime");
builder.Property(e => e.TfaFechaModificacion).HasColumnName("tfa_fecha_modificacion").HasColumnType("datetime");

builder.HasIndex(e => e.TfaNombre).IsUnique().HasDatabaseName("UQ_TiposFase_Nombre");
```

### 2.4 Faltantes exactos

**7 entidades por crear** en `Entities/`:
`DiaFeriado`, `Foto`, `LogisticaVisita`, `DisponibilidadHorario`, `AceptacionLegal`, `Recordatorio`, `Notificacion`

**18 configuraciones por crear** en `Data/Configurations/`:
`AsesorComercial`, `Ciudad`, `TipoCargador`, `DiaFeriado`, `Cliente`, `Vehiculo`, `Formulario`,
`HistorialEstadoFormulario`, `ReporteDatoIncorrecto`, `SitioInstalacion`, `CondicionesElectricas`,
`CondicionesFisicas`, `Foto`, `LogisticaVisita`, `DisponibilidadHorario`, `AceptacionLegal`,
`Recordatorio`, `Notificacion`

**Capas que no existen todavía:**
`Dtos/Catalogos/` · `Services/Catalogos/` · `Services/Formularios/` ·
`Controllers/CatalogosController.cs` · el proyecto de pruebas `../ProyectosExternosApi.Tests`

Lo que ya existía antes de todo esto y **no se debe tocar ni romper**:
`Dtos/EstadoReporteDto.cs`, `Services/IEstadoReporteService.cs`, `Services/EstadoReporteService.cs`,
`Controllers/EstadosReporteController.cs`, `Entities/EstadoReporte.cs`,
`Controllers/WeatherForecastController.cs`, `WeatherForecast.cs`.
El endpoint `GET /api/EstadosReporte` debe seguir devolviendo exactamente
`{id, nombre, fechaCreacion, fechaModificacion}`.

---

## 3. Diez trampas que ya nos costaron tiempo

1. **`HasColumnType("datetime")` es obligatorio** en toda propiedad `DateTime`. Sin él EF envía `datetime2`
   y las comparaciones de fecha fallan **en silencio** contra columnas `datetime`.
2. **`ValueGeneratedNever()` en las PK manuales.** Los catálogos cerrados (`tbl_TiposFase`, `tbl_TiposConector`,
   `tbl_EstadosFormulario`…) tienen PK asignada a mano. Sin esto, el primer `INSERT` revienta.
   Cruza **siempre** contra la marca `IDENTITY` de `COLUMNAS.txt`: `pca_id` **sí** es IDENTITY aunque sea
   `tinyint`, mientras `tcn_id` y `tfa_id` no lo son.
3. **`char(1)` se modela como `string` en la entidad**, nunca como `bool`. La conversión a `bool` ocurre
   en el DTO usando `Banderas`. Las columnas `'A'/'I'` de estado **no se exponen** en el JSON: el service
   filtra y devuelve solo activos.
4. **Cero relaciones para las columnas de auditoría de usuario** (`*_id_usuario_creacion`,
   `*_id_usuario_modificacion`, `hef_id_usuario`, `rdi_id_usuario_resuelve`). Quedan como `int?` escalares.
   Configurarlas genera decenas de relaciones hacia `Usuario` y errores de rutas de cascada múltiples.
5. **Los catálogos nunca declaran colecciones.** Solo existen las navegaciones de la lista cerrada de la
   sección 6 de `CONVENCIONES.md`.
6. **Prohibido `DateTime.Now` / `UtcNow` / `Today`** fuera de `Common/Tiempo/RelojSistema.cs`. Todo lo demás
   inyecta `IReloj`. Sin esto no se pueden probar las reglas de 3 días y 5 días hábiles.
7. **No usar `FluentAssertions`.** Su licencia pasó a comercial desde la versión 8. Usa el `Assert` de xUnit.
8. **El proyecto de pruebas va como carpeta HERMANA** (`c:\codigo\ProyectosExternosBYD\ProyectosExternosApi.Tests`),
   nunca anidada dentro del proyecto del API: el globbing del `.csproj` compilaría los tests.
9. **`byd.fn_EsDiaHabil` tiene un defecto**: ignora `dfe_es_recurrente_anual`, así que un feriado marcado como
   recurrente en 2026 no se detecta en 2027 y la fecha de corte sale mal. **Por eso el cálculo de días hábiles
   va en C#**, no llamando a la función SQL. Ya está decidido; no lo revuelvas.
10. **Nunca escribas en la base.** Es única y compartida (dev y pruebas usan `EasyProyectosExternos`).
    Solo `SELECT`. Y el script `001_CreateDatabase_EasyProyectosExternos.sql` empieza con `DROP DATABASE`:
    **no lo ejecutes jamás**.

---

## 4. Tareas pendientes

Alcance de este hito: cerrar los **bloques 0, 1 y 2** del plan. El resultado esperado es
`dotnet build` en verde, `dotnet test` en verde y **15 endpoints GET probables desde Swagger**.

### C-01 · Crear las 7 entidades faltantes  — 2 h
**Capa:** Entity · **Depende de:** — · **Archivos:** `Entities/{Clase}.cs`

Clases y tablas: `DiaFeriado`→`tbl_DiasFeriados` · `Foto`→`tbl_Fotos` ·
`LogisticaVisita`→`tbl_LogisticaVisita` · `DisponibilidadHorario`→`tbl_DisponibilidadHorario` ·
`AceptacionLegal`→`tbl_AceptacionesLegales` · `Recordatorio`→`tbl_Recordatorios` ·
`Notificacion`→`tbl_Notificaciones`

Una propiedad por columna de `COLUMNAS.txt`, en el mismo orden, con el tipo y la anulabilidad de la
sección 3.2 de `CONVENCIONES.md`. Navegaciones permitidas:
`Foto.SitioInstalacion`, `Foto.TipoFoto` · `LogisticaVisita.Formulario` ·
`DisponibilidadHorario.Formulario/.DiaSemana/.FranjaHoraria` ·
`AceptacionLegal.Formulario/.TextoLegalMetros/.TextoLegalDatos` ·
`Recordatorio.Formulario/.CanalNotificacion/.EstadoNotificacion` ·
`Notificacion.Formulario/.TipoNotificacion/.AsesorComercial/.CanalNotificacion/.EstadoNotificacion`.
`DiaFeriado` sin navegaciones. Ojo: `dfe_fecha` es `date` → `DateOnly`.

**Done cuando:** los 26 errores CS0246 desaparecen (aparecerán los de los servicios: es lo esperado).

### C-02 · Crear las 18 configuraciones EF faltantes — 4 h
**Capa:** Data · **Depende de:** C-01 · **Archivos:** `Data/Configurations/{Clase}Configuration.cs`

Aplica las 12 reglas de la sección 5 de `CONVENCIONES.md`. Puntos críticos:

- `frm_token` es `uniqueidentifier` → `Guid`, con `UQ_Formularios_Token`.
- `veh_fecha_estimada_entrega` y `tle_fecha_vigencia_desde` son `date` → `DateOnly` + `HasColumnType("date")`.
- `fho_hora_inicio`/`fho_hora_fin` son `time(0)` → `TimeOnly` + `HasColumnType("time(0)")`.
- `sit_latitud`/`sit_longitud`: `HasPrecision(9, 6)`. `cfi_distancia_estimada_metros`: `HasPrecision(6, 2)`.
- `tle_contenido` es `nvarchar(MAX)` → **sin** `HasMaxLength`.
- **Relaciones 1:1 con PK compartida** (`CondicionesElectricas`, `CondicionesFisicas`, `LogisticaVisita`,
  `AceptacionLegal`): `HasOne(...).WithOne(...).HasForeignKey<Hija>(...)`, y esas PK **no** son IDENTITY.
- Respeta `DEL:CASCADE` de `LLAVES.txt` (`SitiosInstalacion`, `CondicionesElectricas`, `CondicionesFisicas`,
  `Fotos`, `LogisticaVisita`, `DisponibilidadHorario`, `AceptacionesLegales`) → `DeleteBehavior.Cascade`.
  Todo lo demás → `DeleteBehavior.Restrict`.
- `AceptacionLegal` tiene **dos** FK a `TextoLegal`; ambas `.WithMany()`, Restrict, con su `HasConstraintName`.
- `Vehiculo.AsesorVenta` apunta a `AsesorComercial` por `veh_id_asesor_venta`.

**Done cuando:** `dotnet build` compila salvo los errores de los servicios aún inexistentes.

### C-03 · Auditar las 33 entidades y 22 configuraciones ya escritas — 3 h
**Capa:** Data · **Depende de:** C-02

Se escribieron con agentes en paralelo que fueron interrumpidos: **verifícalas, no confíes en ellas.**
Recorre `COLUMNAS.txt` entero y comprueba, tabla por tabla: una propiedad por columna (275 en total en las
40 entidades), tipo y anulabilidad exactos, `HasColumnName` en todas, `HasColumnType("datetime")` sin
omisiones, `ValueGeneratedNever` vs `OnAdd` correcto, y los `UQ|`/`IX|` con su `HasDatabaseName`.

**Done cuando:** existe una lista escrita de discrepancias encontradas y corregidas, y el conteo de
propiedades por entidad cuadra con `COLUMNAS.txt`.

### C-04 · Validar el modelo EF contra SQL Server real — 2 h
**Capa:** Test · **Depende de:** C-03

Escribe un test de integración que instancie el `AppDbContext` real y ejecute un `Take(1)` (o `AnyAsync`)
**por cada uno de los 40 `DbSet`**. Eso fuerza a EF a traducir el mapeo completo y revienta si un
`HasColumnName` o un tipo está mal. Márcalo `[Trait("Categoria","Integracion")]`.
**Solo lecturas: ni un INSERT/UPDATE/DELETE.**

**Done cuando:** los 40 `DbSet` responden sin excepción de traducción.

### C-05 · DTOs de catálogo — 2 h
**Capa:** DTO · **Depende de:** — · **Archivos:** `Dtos/Catalogos/*.cs`, namespace `ProyectosExternosApi.Dtos.Catalogos`

| Archivo | Forma |
|---|---|
| `CatalogoDto` | `int Id`, `string Nombre`, `DateTime FechaCreacion`, `DateTime? FechaModificacion` |
| `ReferenciaDto` | `int Id`, `string Nombre` (para anidar, sin fechas) |
| `CiudadDto` | `: CatalogoDto` + `int IdProvincia` |
| `TipoInmuebleDto` | `: CatalogoDto` + `bool RequiereAutorizacionCopropiedad`, `bool PermiteTextoLibre` |
| `EmpresaDistribuidoraDto` | `: CatalogoDto` + `int IdProvincia` |
| `TipoFotoDto` | `: CatalogoDto` + `SeccionFoto SeccionAsociada`, `int CantidadMaxima`, `bool Obligatoria` |
| `FranjaHorariaDto` | `: CatalogoDto` + `TimeOnly HoraInicio`, `TimeOnly HoraFin` |
| `ModeloVehiculoDto` | `: CatalogoDto` + `string? Segmento`, `TipoPropulsion TipoPropulsion` |
| `PotenciaCargadorDto` | `int Id`, `decimal ValorKw`, `string Descripcion` |
| `TipoCargadorDto` | `int Id`, `string Modelo`, `ReferenciaDto? Marca`, `PotenciaCargadorDto? Potencia`, `ReferenciaDto? TipoFase`, `ReferenciaDto? TipoConector`, `DateTime FechaCreacion`, `DateTime? FechaModificacion` |
| `AsesorComercialDto` | `: CatalogoDto` + `string CorreoElectronico`, `string Telefono` |
| `TextoLegalDto` | `int Id`, `TipoTextoLegal TipoTexto`, `int Version`, `string Contenido`, `DateOnly FechaVigenciaDesde` |
| `EnumsCatalogo` | `SeccionFoto { Electrica, Fisica, Legal }`, `TipoTextoLegal { MetrosAdicionales, TratamientoDatos }`, `TipoPropulsion { BEV, PHEV }` |

Los ids se exponen como `int` aunque en SQL sean `tinyint`/`smallint` (igual que `EstadoReporteDto.Id`).
`mve_segmento` es NULL en SQL → `string? Segmento`, y debe salir como `null` en JSON, no como cadena vacía.

**Done cuando:** compila y los nombres JSON resultantes coinciden con la sección 6 de este documento.

### C-06 · Service de catálogos — 4 h
**Capa:** Service · **Depende de:** C-05, C-02 · **Archivos:** `Services/Catalogos/ICatalogoService.cs`, `CatalogoService.cs`

Los 14 métodos `async` con `CancellationToken cancellationToken = default`:
`ObtenerProvinciasAsync`, `ObtenerCiudadesAsync(int? idProvincia)`, `ObtenerTiposInmuebleAsync`,
`ObtenerTiposParqueoAsync`, `ObtenerEmpresasDistribuidorasAsync(int? idProvincia)`, `ObtenerTiposFotoAsync`,
`ObtenerDiasSemanaAsync`, `ObtenerFranjasHorariasAsync`, `ObtenerTextosLegalesVigentesAsync`,
`ObtenerTiposDocumentoIdentidadAsync`, `ObtenerModelosVehiculoAsync`, `ObtenerTiposCargadorAsync`,
`ObtenerAgenciasAsync`, `ObtenerAsesoresComercialesAsync`.

- Constructor `(AppDbContext, IMemoryCache, IReloj, ILogger<CatalogoService>)`.
- `AsNoTracking()` + proyección manual con `.Select(...)` + `Take(1000)` + `ToListAsync(ct)`. Sin AutoMapper.
- Filtra `== "A"` **solo** en las tablas que tienen columna de estado (revisa `COLUMNAS.txt`).
- `char(1)` → `bool` con `Banderas`.
- Texto → enum con `Enum.Parse<T>(valor, ignoreCase: true)`. Si un valor de la base no corresponde a
  ningún miembro, `LogWarning` con el id y **omite ese registro** en vez de tumbar el endpoint.
- `ObtenerTextosLegalesVigentesAsync`: por cada `tle_tipo_texto`, el registro activo con
  `tle_fecha_vigencia_desde <= reloj.Hoy` y la mayor `tle_version`. Un elemento por tipo. Usa `IReloj.Hoy`.
- `IMemoryCache` 10 min **solo** para los cerrados (Provincias, TiposInmueble, TiposParqueo, TiposFoto,
  DiasSemana, FranjasHorarias, TiposDocumentoIdentidad), clave con prefijo `catalogo:`, encapsulado en un
  método privado genérico.

**Done cuando:** cada método devuelve el conteo esperado de la sección 6 contra la base real.

### C-07 · Controller de catálogos — 3 h
**Capa:** Controller · **Depende de:** C-06 · **Archivo:** `Controllers/CatalogosController.cs`

Copia el estilo de `EstadosReporteController.cs`. `[Route("api/[controller]")]` → base `api/Catalogos`.
Las 14 acciones con las subrutas de la sección 6. `Ciudades` y `EmpresasDistribuidoras` aceptan
`[FromQuery] int? idProvincia`; si viene y es `<= 0`, lanza
`ValidacionException("idProvincia", "Debe ser un entero positivo.")` — el middleware la traduce a 400.
`[ProducesResponseType]` para 200, 400 (las dos con filtro) y 500 con `ErrorResponse`. Comentarios XML
en español para Swagger. Cero lógica de negocio.

**Done cuando:** los 14 endpoints responden 200 desde Swagger y el filtro inválido responde 400 con el
formato de error estándar.

### C-08 · Días hábiles y guard de edición — 4 h
**Capa:** Service · **Depende de:** C-02 · **Archivos:** `Services/Formularios/` (5 archivos)

`IDiasHabilesService` / `DiasHabilesService`:
`EsDiaHabilAsync(DateOnly)`, `ObtenerFechaLimiteEdicionAsync(DateOnly fechaEntrega)`,
`ContarDiasHabilesAsync(DateOnly desde, DateOnly hasta)`.
No es día hábil si es sábado o domingo, si existe un `DiaFeriado` con `dfe_fecha` exacta, **o** si existe
uno con `dfe_es_recurrente_anual == "S"` cuyo mes y día coincidan (sin importar el año).
Carga los feriados **una vez** con `IMemoryCache` (60 min, clave `feriados:todos`) y evalúa en memoria:
nada de una consulta por día. `ObtenerFechaLimiteEdicionAsync` retrocede `FormularioOptions.DiasHabilesCorte`
días hábiles desde `fechaEntrega` sin contar la fecha de entrega misma, con tope de 400 iteraciones.

`ContextoFormulario` (record): `IdFormulario`, `Token`, `IdVehiculo`, `IdCliente`, `IdEstadoFormulario`,
`NombreEstado`, `EstadoEditable`, `EstadoFinal`, `FechaEstimadaEntrega`, `FechaLimiteEdicion`,
`TieneReportePendiente`, `Editable`, `MotivoNoEditable`.

`IEdicionFormularioGuard` / `EdicionFormularioGuard`:
`ObtenerContextoAsync(Guid token)` — una sola consulta `AsNoTracking` con estado, vehículo y si hay
`ReporteDatoIncorrecto` con `rdi_id_estado_reporte == 1`. Token inexistente → `NoEncontradoException`.
Precedencia de `MotivoNoEditable`:

1. `TieneReportePendiente` → `BLOQUEADO_POR_REPORTE`
2. `EstadoFinal` → `FORMULARIO_COMPLETADO` si el estado es Completo, si no `FORMULARIO_NO_EDITABLE`
3. `!EstadoEditable` → `FORMULARIO_NO_EDITABLE`
4. `reloj.Hoy > FechaLimiteEdicion` → `PLAZO_EDICION_FINALIZADO`
5. en otro caso → `Editable = true`, `MotivoNoEditable = null`

`AsegurarEditableAsync(Guid token)` — lanza `ReglaNegocioException` con el `CodigosError` correspondiente y
mensaje en español dirigido al cliente final. `LogWarning` al bloquear con el id del formulario y **como
máximo los 8 primeros caracteres del token**, nunca el token completo.

**Done cuando:** los tests de C-10 pasan, incluida la matriz de precedencia.

### C-09 · Proyecto de pruebas — 3 h
**Capa:** Test · **Depende de:** C-05

```
dotnet new xunit -o "c:\codigo\ProyectosExternosBYD\ProyectosExternosApi.Tests" -f net9.0
dotnet add ... reference ..\ProyectosExternosApi\ProyectosExternosApi.csproj
dotnet add ... package Microsoft.EntityFrameworkCore.InMemory --version 9.0.14
dotnet add ... package Microsoft.Extensions.TimeProvider.Testing --version 9.10.0
```
Agrégalo a `ProyectosExternosApi.slnx` respetando su formato XML, con ruta
`..\ProyectosExternosApi.Tests\ProyectosExternosApi.Tests.csproj`.
Sin FluentAssertions. Fábrica de `AppDbContext` con `UseInMemoryDatabase` y nombre único por test,
más un `RelojFake : IReloj` con fecha fija (o `FakeTimeProvider`).

### C-10 · Pruebas unitarias — 4 h
**Capa:** Test · **Depende de:** C-06, C-08, C-09

Nombres en español, patrón `Metodo_Escenario_Resultado`. Cobertura mínima:

- **`JsonConfiguracionTests`** — camelCase; un `null` **aparece** en el JSON; enum como string
  (`"Electrica"`); `DateTime` terminando en `Z`; `DateOnly` como `yyyy-MM-dd`; `TimeOnly` como `HH:mm:ss`;
  la deserialización acepta camelCase y **rechaza** PascalCase.
- **`BanderasTests`** — `EsSi`, `EsActivo`, `ASiNo`, `AEstado` y variantes anulables.
- **`DiasHabilesServiceTests`** — sábado y domingo no hábiles; feriado con fecha exacta;
  **un feriado `dfe_es_recurrente_anual = "S"` de 2026 NO es hábil en 2027** (esta es la prueba más
  importante del grupo: cubre el defecto de la función SQL); uno con `"N"` de 2026 **sí** es hábil en 2027;
  `ObtenerFechaLimiteEdicionAsync` con un caso que cruza fin de semana y otro que cruza feriado.
- **`CatalogoServiceTests`** — excluye estado `"I"`; `ObtenerCiudadesAsync` filtra por provincia y sin
  filtro devuelve todas; `TiposInmueble` convierte `'S'/'N'` a bool (tipo 2 requiere autorización, tipo 4
  permite texto libre); `TextosLegalesVigentes` devuelve uno por tipo, escoge la versión mayor e ignora
  las de vigencia futura.
- **`EdicionFormularioGuardTests`** — estados 1 y 2 dentro de plazo editables; reporte pendiente →
  `BLOQUEADO_POR_REPORTE` y `AsegurarEditableAsync` lanza con código `FORMULARIO_BLOQUEADO`;
  fuera de plazo → `PLAZO_EDICION_FINALIZADO`; estado 4 → `FORMULARIO_COMPLETADO`; estado 5 no editable;
  token inexistente → `NoEncontradoException`; **con reporte pendiente Y fuera de plazo gana
  `BLOQUEADO_POR_REPORTE`**.
- **Casos frontera de días hábiles** que conviene no olvidar: entrega en lunes, corte que cae en feriado,
  entrega hoy mismo, entrega en el pasado.

Todo determinista: fija siempre la fecha con el reloj falso, nunca la real.

### C-11 · Verificación funcional contra la base real — 2 h
**Capa:** Test · **Depende de:** C-07, C-08, C-10

Levanta el API y prueba de verdad (sección 5). Guarda las respuestas JSON crudas en `docs/respuestas/`:
son el mock que necesita el compañero de Angular.

### C-12 · Entregar el contrato al frontend — 1 h
**Capa:** DTO · **Depende de:** C-11

Exporta `swagger.json`, y entrega junto a él la sección 6 de este documento y las respuestas reales
capturadas. Confirma con el compañero de Angular que generó sus interfaces TypeScript sin ajustes a mano.

**Total del hito: ~34 h ≈ 4,5 días hábiles.**
Ruta crítica: C-01 → C-02 → C-03 → C-06 → C-07 → C-11.

---

## 5. Comandos de verificación

```powershell
# Compilar
cd c:\codigo\ProyectosExternosBYD\ProyectosExternosApi
dotnet build

# Pruebas
dotnet test ..\ProyectosExternosApi.Tests\ProyectosExternosApi.Tests.csproj

# Levantar el API (la cadena de conexión ya está en User Secrets; no la escribas en ningún archivo)
dotnet run --launch-profile http          # http://localhost:5009

# Probar (en otra consola)
curl http://localhost:5009/api/EstadosReporte
curl http://localhost:5009/api/Catalogos/Provincias
curl "http://localhost:5009/api/Catalogos/Ciudades?idProvincia=19"
curl "http://localhost:5009/api/Catalogos/Ciudades?idProvincia=-1"     # debe dar 400 con ErrorResponse
curl http://localhost:5009/swagger/v1/swagger.json

# Simular una fecha para probar el corte de edición (solo fuera de producción)
curl -H "X-Fecha-Simulada: 2026-09-10" http://localhost:5009/api/Catalogos/TextosLegales/Vigentes

# Consultar la base (SOLO LECTURA)
sqlcmd -S 192.168.147.14 -U sa -P <password> -d EasyProyectosExternos -C -h -1 -W -Q "SELECT COUNT(*) FROM byd.tbl_Provincias"

# Restaurar la cadena de conexión si el API no arranca
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "..." --project ProyectosExternosApi.csproj
```

En cada respuesta verifica: **(a)** todas las claves en camelCase, **(b)** los `null` presentes y no
omitidos, **(c)** `datetime` terminando en `Z`, **(d)** `DateOnly` como `yyyy-MM-dd`, **(e)** `TimeOnly`
como `HH:mm:ss`, **(f)** enums como string.

---

## 6. Contrato de los 14 endpoints de catálogo

Todos son `GET`, públicos, sin autenticación. Base: `api/Catalogos`.

| Ruta | Response | Filas esperadas |
|---|---|---|
| `/Provincias` | `CatalogoDto[]` | **24** |
| `/Ciudades` · `?idProvincia=19` | `CiudadDto[]` | **22** · **4** |
| `/TiposInmueble` | `TipoInmuebleDto[]` | **4** |
| `/TiposParqueo` | `CatalogoDto[]` | **3** |
| `/EmpresasDistribuidoras` · `?idProvincia=19` | `EmpresaDistribuidoraDto[]` | **8** · **1** |
| `/TiposFoto` | `TipoFotoDto[]` | **6** |
| `/DiasSemana` | `CatalogoDto[]` | **7** |
| `/FranjasHorarias` | `FranjaHorariaDto[]` | **2** |
| `/TextosLegales/Vigentes` | `TextoLegalDto[]` | **2** |
| `/TiposDocumentoIdentidad` | `CatalogoDto[]` | **3** |
| `/ModelosVehiculo` | `ModeloVehiculoDto[]` | **10** |
| `/TiposCargador` | `TipoCargadorDto[]` | **6** |
| `/Agencias` | `CatalogoDto[]` | **4** |
| `/AsesoresComerciales` | `AsesorComercialDto[]` | **1** |

Más el preexistente `GET /api/EstadosReporte` → `EstadoReporteDto[]`, **2** filas.

### Payloads de referencia

```json
// GET /api/Catalogos/Provincias
[ { "id": 19, "nombre": "Pichincha", "fechaCreacion": "2026-07-31T14:02:11Z", "fechaModificacion": null } ]

// GET /api/Catalogos/TiposInmueble
[ { "id": 2, "nombre": "Departamento en conjunto/copropiedad",
    "requiereAutorizacionCopropiedad": true, "permiteTextoLibre": false,
    "fechaCreacion": "2026-07-31T14:02:11Z", "fechaModificacion": null } ]

// GET /api/Catalogos/TiposFoto
[ { "id": 1, "nombre": "Tablero eléctrico principal abierto", "seccionAsociada": "Electrica",
    "cantidadMaxima": 2, "obligatoria": true,
    "fechaCreacion": "2026-07-31T14:02:11Z", "fechaModificacion": null } ]

// GET /api/Catalogos/FranjasHorarias
[ { "id": 1, "nombre": "Mañana", "horaInicio": "08:00:00", "horaFin": "13:00:00",
    "fechaCreacion": "2026-07-31T14:02:11Z", "fechaModificacion": null } ]

// GET /api/Catalogos/ModelosVehiculo   (ojo: segmento puede venir null)
[ { "id": 3, "nombre": "Yuan Plus (Atto 3)", "segmento": "SUV", "tipoPropulsion": "BEV",
    "fechaCreacion": "2026-07-31T14:02:11Z", "fechaModificacion": null } ]

// GET /api/Catalogos/TiposCargador
[ { "id": 1, "modelo": "BYD Home Charger 7.4kW Monofásico Type 2",
    "marca": { "id": 1, "nombre": "BYD" },
    "potencia": { "id": 1, "valorKw": 7.4, "descripcion": "7.4 kW" },
    "tipoFase": { "id": 1, "nombre": "Monofásico" },
    "tipoConector": { "id": 2, "nombre": "Type 2 (Mennekes)" },
    "fechaCreacion": "2026-07-31T14:02:11Z", "fechaModificacion": null } ]

// GET /api/Catalogos/TextosLegales/Vigentes
[ { "id": 1, "tipoTexto": "MetrosAdicionales", "version": 1,
    "contenido": "[TEXTO PROVISIONAL] Declaro conocer que...", "fechaVigenciaDesde": "2026-01-01" } ]
```

### Formato de error estándar (idéntico en todos los endpoints)

```json
{
  "traceId": "0HN7GK3M9P1QT:00000003",
  "codigo": "VALIDACION",
  "mensaje": "La solicitud contiene errores de validación.",
  "detalles": [ { "campo": "idProvincia", "mensaje": "Debe ser un entero positivo." } ]
}
```

`detalles` siempre presente (array vacío si no aplica). Códigos: `VALIDACION`, `FORMULARIO_INCOMPLETO`,
`ARCHIVO_INVALIDO`, `NO_ENCONTRADO`, `FORMULARIO_BLOQUEADO`, `PLAZO_EDICION_FINALIZADO`,
`FORMULARIO_NO_EDITABLE`, `RECURSO_DUPLICADO`, `TIPO_CONTENIDO_NO_SOPORTADO`, `ERROR_INTERNO`.

Los catálogos devuelven **array plano**, sin envelope de paginación (igual que el `GET /api/EstadosReporte`
que ya existía). El envelope `{ items, pagina, tamanoPagina, total, totalPaginas }` queda reservado para
los listados internos del tablero, que están fuera de alcance.

---

## 7. Decisiones ya tomadas — no re-litigar

| Tema | Decisión |
|---|---|
| Fechas | `DateTime` sale como ISO 8601 **UTC con `Z`**. La base guarda hora local de Ecuador (`GETDATE()`), offset fijo **−05:00**, sin horario de verano. `date` → `"yyyy-MM-dd"` sin hora. `time(0)` → `"HH:mm:ss"` |
| Decimales | Número JSON, no string. Redondeo `MidpointRounding.AwayFromZero` a la escala de la columna **antes de persistir**. `System.Text.Json` no rellena ceros: `12.50` sale como `12.5` y el formateo es del front |
| Enums | Siempre **string** con el nombre literal que está en SQL (`"Electrica"`, `"BEV"`), nunca número |
| Booleanos | `char(1)` `'S'/'N'` y `'A'/'I'` → `bool`. El API nunca expone la letra |
| GUID | `frm_token` como string minúscula con guiones. Ruta con constraint `{token:guid}` |
| Autenticación | **Ninguna** en este hito. Identidad simulada con header `X-Usuario-Id` (default 1 = `mfernandez`) a través de `IUsuarioActual`. Cuando entre JWT solo cambia esa implementación |
| Almacenamiento de fotos | Disco local, ruta configurable en `Almacenamiento:RutaRaiz`; en la base solo la ruta **relativa** |
| Jobs | Arrancan **deshabilitados** (`Recordatorios:Habilitado`, `CorteEdicion:Habilitado` en `false`) para que no muevan estados a media prueba; se disparan por endpoint manual |
| Secciones 2 y 3 del formulario | Obligatorias **al enviar**, opcionales al guardar, controlado por `Completitud:ExigirSecciones` |
| Multi-sitio | N sitios por formulario, máximo 5 (`Formulario:MaximoSitios`) |
| Capa Repository | **No se agrega.** El service inyecta `AppDbContext` directo, como ya hacía `EstadoReporteService` |
| Mapeo EF | `IEntityTypeConfiguration` por entidad en vez de un `OnModelCreating` gigante. Con 40 tablas el método inline era inmanejable |

---

## 8. Pendientes con el compañero de BDD

En orden de urgencia. Solo el primero bloquea.

| ID | Ajuste | ¿Bloquea? |
|---|---|---|
| **A-16** | **Quitar el bloque `DROP DATABASE` del script `001`** y marcarlo `-- YA EJECUTADO. NO VOLVER A CORRER.` Es lo único que impide que una re-ejecución borre el trabajo de todos | **Sí, operativo** |
| **A-03** | Cargar los feriados de **2027 y 2028**; hoy solo hay 2026 | Sí, para QA con entregas en 2027 |
| **A-02** | `frm_id_canal_envio TINYINT NULL` + FK a `tbl_CanalesNotificacion` (la RN9 pide recordar por el canal original) | Sí, para el job de recordatorios (bloque 9) |
| **A-18** | Script `002_SeedPruebas` **idempotente** con 8 escenarios de tokens fijos y legibles | Sí, para que el front y QA no dependan del backend |
| **A-19** | Script `003_ResetPruebas` **quirúrgico**: borra solo los formularios sembrados por token, jamás `TRUNCATE` | No |
| **A-04** | Usuario con `usr_id_rol = 1` (Administrador); hoy solo existe `mfernandez` con rol 2 | No (el `usr_id = 1` existente sirve), sí antes de JWT |
| **A-01** | Corregir `byd.fn_EsDiaHabil` para respetar `dfe_es_recurrente_anual` | No (el cálculo va en C#), pero la función sigue mal para reportes |
| **A-05** | `frm_fecha_modificacion` + `frm_id_usuario_modificacion` en `tbl_Formularios` | No |
| **A-06** | `fot_tipo_contenido NVARCHAR(100)` en `tbl_Fotos` | No |
| **A-07** | Decidir entre `sit_autorizacion_adjunto_ruta` y el tipo de foto 6 (`Legal`): hoy están duplicados | No |
| **A-09** | Índice único filtrado: un solo reporte pendiente por formulario | No |
| **A-11/12/13** | Índices de apoyo: `Fotos(sitio,tipo)`, `TextosLegales(tipo,vigencia,version)`, `Formularios(estado,ultima_actividad)` | No |

**Seguridad, aparte:** la contraseña de `sa` estuvo versionada en `appsettings.json`. La cadena ya se movió
a User Secrets, pero **la contraseña sigue expuesta en el historial y debe rotarse**. Verifica el estado
real de `appsettings.json` antes de asumir que está resuelto.

---

## 9. Hoja de ruta posterior (fuera de este hito)

Del plan completo, ~138 h restantes tras cerrar este hito:

| Bloque | Contenido | Est. |
|---|---|---|
| 3 | Back-office: `POST /Formularios` (cliente + vehículo + token en transacción), reenvío de enlace, abstracción `INotificacionSender` con bandeja de salida | 14 h |
| 4 | `GET /api/Formularios/{token}`: el DTO agregado completo del formulario público | 16 h |
| 5 | Sitios de instalación: CRUD, orden, reglas RN4/RN5, condiciones eléctricas y físicas | 20 h |
| 6 | Fotos: almacenamiento, validación por magic bytes, límite por tipo desde `tfo_cantidad_maxima` | 13 h |
| 7 | Logística, disponibilidad, aceptaciones legales versionadas, reporte de dato incorrecto y su resolución | 17 h |
| 8 | Validador de completitud y `POST /Enviar` con la lista de campos pendientes | 13 h |
| 9 | Jobs de recordatorios y de corte de edición, endpoints de disparo manual | 15 h |
| 10 | Logging estructurado, documentación Swagger, entrega del contrato | 7 h |
| Extras del entorno de pruebas | Bandeja de salida, reset por token, colección `.http`, guía para QA | 8 h |
| Opcionales | JWT (4 h), rate limiting (2 h), FluentValidation (3 h), Serilog (2 h), health checks (1 h) | 12 h |

Riesgo principal de desviación: el **validador de completitud** y el **corte de días hábiles**. Concentran
la ambigüedad de la historia de usuario (las secciones 2 y 3 dicen "(Opcional)" en el título pero marcan
todos sus campos como obligatorios) y ya están mitigados con la bandera `Completitud:ExigirSecciones` y con
el cálculo de días hábiles en C#.
