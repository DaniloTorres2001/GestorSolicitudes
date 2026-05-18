using GestorSolicitudes.Api.Data;
using GestorSolicitudes.Api.DTOs;
using GestorSolicitudes.Api.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestorSolicitudes.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("resumen")]
    public async Task<ActionResult<DashboardResumenDto>> GetResumen()
    {
        var hoy = DateTime.UtcNow.Date;

        var total = await _context.Solicitudes.CountAsync();

        var abiertas = await _context.Solicitudes.CountAsync(x =>
            x.Estado != EstadoSolicitud.Cerrada &&
            x.Estado != EstadoSolicitud.Cancelada
        );

        var criticas = await _context.Solicitudes.CountAsync(x =>
            x.Prioridad == PrioridadSolicitud.Critica
        );

        var vencidas = await _context.Solicitudes.CountAsync(x =>
            x.FechaVencimiento.HasValue &&
            x.FechaVencimiento.Value.Date < hoy &&
            x.Estado != EstadoSolicitud.Cerrada &&
            x.Estado != EstadoSolicitud.Cancelada
        );

        var cerradas = await _context.Solicitudes.CountAsync(x =>
            x.Estado == EstadoSolicitud.Cerrada
        );

        return Ok(new DashboardResumenDto
        {
            TotalSolicitudes = total,
            Abiertas = abiertas,
            Criticas = criticas,
            Vencidas = vencidas,
            Cerradas = cerradas
        });
    }
}