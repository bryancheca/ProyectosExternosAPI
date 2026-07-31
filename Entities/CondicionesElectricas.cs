namespace ProyectosExternosApi.Entities
{
    public class CondicionesElectricas
    {
        public int CelIdSitioInstalacion { get; set; }
        public short CelIdEmpresaDistribuidora { get; set; }
        public string CelNumeroCuentaSuministro { get; set; } = string.Empty;
        public DateTime? CelFechaModificacion { get; set; }

        public SitioInstalacion? SitioInstalacion { get; set; }
        public EmpresaDistribuidora? EmpresaDistribuidora { get; set; }
    }
}
