using Microsoft.EntityFrameworkCore;
using ProyectosExternosApi.Entities;

namespace ProyectosExternosApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Seguridad y organización
        public DbSet<Rol> Roles => Set<Rol>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<AsesorComercial> AsesoresComerciales => Set<AsesorComercial>();
        public DbSet<Agencia> Agencias => Set<Agencia>();

        // Geografía
        public DbSet<Provincia> Provincias => Set<Provincia>();
        public DbSet<Ciudad> Ciudades => Set<Ciudad>();

        // Catálogos de cliente y vehículo
        public DbSet<TipoDocumentoIdentidad> TiposDocumentoIdentidad => Set<TipoDocumentoIdentidad>();
        public DbSet<ModeloVehiculo> ModelosVehiculo => Set<ModeloVehiculo>();

        // Catálogos de cargador
        public DbSet<MarcaCargador> MarcasCargador => Set<MarcaCargador>();
        public DbSet<PotenciaCargador> PotenciasCargador => Set<PotenciaCargador>();
        public DbSet<TipoConector> TiposConector => Set<TipoConector>();
        public DbSet<TipoFase> TiposFase => Set<TipoFase>();
        public DbSet<TipoCargador> TiposCargador => Set<TipoCargador>();

        // Catálogos del sitio de instalación
        public DbSet<TipoInmueble> TiposInmueble => Set<TipoInmueble>();
        public DbSet<TipoParqueo> TiposParqueo => Set<TipoParqueo>();
        public DbSet<EmpresaDistribuidora> EmpresasDistribuidoras => Set<EmpresaDistribuidora>();
        public DbSet<TipoFoto> TiposFoto => Set<TipoFoto>();

        // Catálogos de agenda y calendario
        public DbSet<DiaSemana> DiasSemana => Set<DiaSemana>();
        public DbSet<FranjaHoraria> FranjasHorarias => Set<FranjaHoraria>();
        public DbSet<DiaFeriado> DiasFeriados => Set<DiaFeriado>();

        // Catálogos de estado y notificación
        public DbSet<EstadoFormulario> EstadosFormulario => Set<EstadoFormulario>();
        public DbSet<EstadoReporte> EstadosReporte => Set<EstadoReporte>();
        public DbSet<TipoNotificacion> TiposNotificacion => Set<TipoNotificacion>();
        public DbSet<CanalNotificacion> CanalesNotificacion => Set<CanalNotificacion>();
        public DbSet<EstadoNotificacion> EstadosNotificacion => Set<EstadoNotificacion>();
        public DbSet<TextoLegal> TextosLegales => Set<TextoLegal>();

        // Dominio
        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Vehiculo> Vehiculos => Set<Vehiculo>();
        public DbSet<Formulario> Formularios => Set<Formulario>();
        public DbSet<HistorialEstadoFormulario> HistorialEstadosFormulario => Set<HistorialEstadoFormulario>();
        public DbSet<ReporteDatoIncorrecto> ReportesDatoIncorrecto => Set<ReporteDatoIncorrecto>();
        public DbSet<SitioInstalacion> SitiosInstalacion => Set<SitioInstalacion>();
        public DbSet<CondicionesElectricas> CondicionesElectricas => Set<CondicionesElectricas>();
        public DbSet<CondicionesFisicas> CondicionesFisicas => Set<CondicionesFisicas>();
        public DbSet<Foto> Fotos => Set<Foto>();
        public DbSet<LogisticaVisita> LogisticaVisita => Set<LogisticaVisita>();
        public DbSet<DisponibilidadHorario> DisponibilidadHorario => Set<DisponibilidadHorario>();
        public DbSet<AceptacionLegal> AceptacionesLegales => Set<AceptacionLegal>();
        public DbSet<Recordatorio> Recordatorios => Set<Recordatorio>();
        public DbSet<Notificacion> Notificaciones => Set<Notificacion>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // El mapeo vive en Data/Configurations/*Configuration.cs (EF Core DB-first, sin migraciones).
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
