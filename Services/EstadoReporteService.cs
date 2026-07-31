using Microsoft.EntityFrameworkCore;
using ProyectosExternosApi.Data;
using ProyectosExternosApi.Dtos;

namespace ProyectosExternosApi.Services
{
    public class EstadoReporteService : IEstadoReporteService
    {
        private readonly AppDbContext _context;

        public EstadoReporteService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<EstadoReporteDto>> GetEstadosReporteAsync(CancellationToken cancellationToken = default)
        {
            return await _context.EstadosReporte
                .OrderBy(e => e.EreId)
                .Take(1000)
                .Select(e => new EstadoReporteDto
                {
                    Id = e.EreId,
                    Nombre = e.EreNombre,
                    FechaCreacion = e.EreFechaCreacion,
                    FechaModificacion = e.EreFechaModificacion
                })
                .ToListAsync(cancellationToken);
        }
    }
}
