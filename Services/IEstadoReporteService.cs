using ProyectosExternosApi.Dtos;

namespace ProyectosExternosApi.Services
{
    public interface IEstadoReporteService
    {
        Task<List<EstadoReporteDto>> GetEstadosReporteAsync(CancellationToken cancellationToken = default);
    }
}
