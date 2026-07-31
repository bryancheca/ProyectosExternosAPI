namespace ProyectosExternosApi.Entities
{
    public class CondicionesFisicas
    {
        public int CfiIdSitioInstalacion { get; set; }
        public byte CfiIdTipoParqueo { get; set; }
        public decimal CfiDistanciaEstimadaMetros { get; set; }
        public DateTime? CfiFechaModificacion { get; set; }

        public SitioInstalacion? SitioInstalacion { get; set; }
        public TipoParqueo? TipoParqueo { get; set; }
    }
}
