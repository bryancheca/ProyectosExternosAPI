using Microsoft.AspNetCore.Mvc;
using ProyectosExternosApi.Dtos;
using ProyectosExternosApi.Services;

namespace ProyectosExternosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstadosReporteController : ControllerBase
    {
        private readonly IEstadoReporteService _estadoReporteService;

        public EstadosReporteController(IEstadoReporteService estadoReporteService)
        {
            _estadoReporteService = estadoReporteService;
        }

        [HttpGet]
        public async Task<ActionResult<List<EstadoReporteDto>>> Get(CancellationToken cancellationToken)
        {
            var estadosReporte = await _estadoReporteService.GetEstadosReporteAsync(cancellationToken);
            return Ok(estadosReporte);
        }
    }
}
