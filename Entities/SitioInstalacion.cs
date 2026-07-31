namespace ProyectosExternosApi.Entities
{
    public class SitioInstalacion
    {
        public int SitId { get; set; }
        public int SitIdFormulario { get; set; }
        public byte SitOrden { get; set; }
        public byte SitIdTipoInmueble { get; set; }
        public string? SitTipoInmuebleOtroTexto { get; set; }
        public byte SitIdProvincia { get; set; }
        public short SitIdCiudad { get; set; }
        public string SitDireccionExacta { get; set; } = string.Empty;
        public string? SitReferenciaAdicional { get; set; }
        public decimal? SitLatitud { get; set; }
        public decimal? SitLongitud { get; set; }
        public string? SitAceptaAutorizacionCopropiedad { get; set; }
        public string? SitAutorizacionAdjuntoRuta { get; set; }
        public DateTime SitFechaCreacion { get; set; }
        public DateTime? SitFechaModificacion { get; set; }

        public Formulario? Formulario { get; set; }
        public TipoInmueble? TipoInmueble { get; set; }
        public Provincia? Provincia { get; set; }
        public Ciudad? Ciudad { get; set; }

        public CondicionesElectricas? CondicionesElectricas { get; set; }
        public CondicionesFisicas? CondicionesFisicas { get; set; }

        public ICollection<Foto> Fotos { get; set; } = new List<Foto>();
    }
}
