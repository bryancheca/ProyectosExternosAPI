namespace ProyectosExternosApi.Entities
{
    public class Vehiculo
    {
        public int VehId { get; set; }
        public int VehIdCliente { get; set; }
        public short VehIdModeloVehiculo { get; set; }
        public short VehIdTipoCargador { get; set; }
        public string VehVin { get; set; } = string.Empty;
        public string? VehPlaca { get; set; }
        public DateOnly VehFechaEstimadaEntrega { get; set; }
        public int? VehIdAsesorVenta { get; set; }
        public short? VehIdAgencia { get; set; }
        public string VehEstado { get; set; } = string.Empty;
        public DateTime VehFechaCreacion { get; set; }
        public DateTime? VehFechaModificacion { get; set; }
        public int? VehIdUsuarioCreacion { get; set; }
        public int? VehIdUsuarioModificacion { get; set; }

        public Cliente? Cliente { get; set; }
        public ModeloVehiculo? ModeloVehiculo { get; set; }
        public TipoCargador? TipoCargador { get; set; }
        public AsesorComercial? AsesorVenta { get; set; }
        public Agencia? Agencia { get; set; }
    }
}
