namespace ProyectosExternosApi.Entities
{
    public class Formulario
    {
        public int FrmId { get; set; }
        public int FrmIdVehiculo { get; set; }
        public Guid FrmToken { get; set; }
        public byte FrmIdEstadoFormulario { get; set; }
        public int? FrmIdAsesorComercial { get; set; }
        public DateTime FrmFechaCreacion { get; set; }
        public DateTime? FrmFechaEnvioEnlace { get; set; }
        public DateTime? FrmFechaUltimaActividad { get; set; }
        public DateTime? FrmFechaCompletado { get; set; }
        public int? FrmIdUsuarioCreacion { get; set; }

        public Vehiculo? Vehiculo { get; set; }
        public EstadoFormulario? EstadoFormulario { get; set; }
        public AsesorComercial? AsesorComercial { get; set; }

        public LogisticaVisita? LogisticaVisita { get; set; }
        public AceptacionLegal? AceptacionLegal { get; set; }

        public ICollection<SitioInstalacion> Sitios { get; set; } = new List<SitioInstalacion>();
        public ICollection<HistorialEstadoFormulario> Historial { get; set; } = new List<HistorialEstadoFormulario>();
        public ICollection<ReporteDatoIncorrecto> Reportes { get; set; } = new List<ReporteDatoIncorrecto>();
        public ICollection<DisponibilidadHorario> Disponibilidad { get; set; } = new List<DisponibilidadHorario>();
        public ICollection<Recordatorio> Recordatorios { get; set; } = new List<Recordatorio>();
        public ICollection<Notificacion> Notificaciones { get; set; } = new List<Notificacion>();
    }
}
