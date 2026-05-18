using GestorSolicitudes.Api.Data;
using GestorSolicitudes.Api.DTOs;
using GestorSolicitudes.Api.Entities;
using GestorSolicitudes.Api.Enums;
using GestorSolicitudes.Api.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GestorSolicitudes.Api.Controllers;

[ApiController]
[Route("api/solicitudes")]
[Authorize]
public class SolicitudesController : ControllerBase
{
    private readonly AppDbContext _context;

    public SolicitudesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<SolicitudResponseDto>>> GetAll(
        [FromQuery] SolicitudQueryDto query)
    {
        var solicitudesQuery = _context.Solicitudes.AsQueryable();

        if (query.Estado.HasValue)
            solicitudesQuery = solicitudesQuery.Where(x => x.Estado == query.Estado.Value);

        if (query.Prioridad.HasValue)
            solicitudesQuery = solicitudesQuery.Where(x => x.Prioridad == query.Prioridad.Value);

        if (!string.IsNullOrWhiteSpace(query.Texto))
        {
            var texto = query.Texto.Trim().ToLower();

            solicitudesQuery = solicitudesQuery.Where(x =>
                x.Codigo.ToLower().Contains(texto) ||
                x.Titulo.ToLower().Contains(texto) ||
                x.Descripcion.ToLower().Contains(texto) ||
                (x.Responsable != null && x.Responsable.ToLower().Contains(texto))
            );
        }

        var totalItems = await solicitudesQuery.CountAsync();

        var items = await solicitudesQuery
            .OrderByDescending(x => x.FechaCreacion)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(x => ToResponseDto(x))
            .ToListAsync();

        return Ok(new PagedResult<SolicitudResponseDto>
        {
            Items = items,
            TotalItems = totalItems,
            Page = query.Page,
            PageSize = query.PageSize
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SolicitudDetalleDto>> GetById(int id)
    {
        var solicitud = await _context.Solicitudes
            .Include(x => x.Historial)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (solicitud is null)
            return NotFound("Solicitud no encontrada.");

        return Ok(new SolicitudDetalleDto
        {
            Id = solicitud.Id,
            Codigo = solicitud.Codigo,
            Titulo = solicitud.Titulo,
            Descripcion = solicitud.Descripcion,
            Area = solicitud.Area.ToString(),
            Prioridad = solicitud.Prioridad.ToString(),
            Estado = solicitud.Estado.ToString(),
            Responsable = solicitud.Responsable,
            FechaCreacion = solicitud.FechaCreacion,
            FechaVencimiento = solicitud.FechaVencimiento,
            FechaCierre = solicitud.FechaCierre,
            EstaVencida = EstaVencida(solicitud),
            Historial = solicitud.Historial
                .OrderByDescending(x => x.FechaCambio)
                .Select(h => new SolicitudHistorialDto
                {
                    Id = h.Id,
                    EstadoAnterior = h.EstadoAnterior.ToString(),
                    EstadoNuevo = h.EstadoNuevo.ToString(),
                    Usuario = h.Usuario,
                    FechaCambio = h.FechaCambio,
                    Comentario = h.Comentario
                })
                .ToList()
        });
    }

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<SolicitudResponseDto>> Create(SolicitudCreateDto dto)
    {
        if (dto.FechaVencimiento.HasValue &&
            dto.FechaVencimiento.Value.Date < DateTime.UtcNow.Date)
        {
            return BadRequest("La fecha de vencimiento no puede ser anterior al día actual.");
        }
        var solicitud = new Solicitud
        {
            Codigo = await GenerarCodigoSolicitud(),
            Titulo = dto.Titulo,
            Descripcion = dto.Descripcion,
            Area = dto.Area,
            Prioridad = dto.Prioridad,
            Estado = EstadoSolicitud.Nueva,
            Responsable = dto.Responsable,
            FechaCreacion = DateTime.UtcNow,
            FechaVencimiento = dto.FechaVencimiento
        };

        _context.Solicitudes.Add(solicitud);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = solicitud.Id }, ToResponseDto(solicitud));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<SolicitudResponseDto>> Update(int id, SolicitudUpdateDto dto)
    {
        var solicitud = await _context.Solicitudes.FindAsync(id);

        if (dto.FechaVencimiento.HasValue &&
            dto.FechaVencimiento.Value.Date < DateTime.UtcNow.Date)
        {
            return BadRequest("La fecha de vencimiento no puede ser anterior al día actual.");
        }

        if (solicitud is null)
            return NotFound("Solicitud no encontrada.");

        if (solicitud.Estado == EstadoSolicitud.Cerrada)
            return BadRequest("No se pueden editar los campos principales de una solicitud cerrada.");

        solicitud.Titulo = dto.Titulo;
        solicitud.Descripcion = dto.Descripcion;
        solicitud.Area = dto.Area;
        solicitud.Prioridad = dto.Prioridad;
        solicitud.Responsable = dto.Responsable;
        solicitud.FechaVencimiento = dto.FechaVencimiento;

        await _context.SaveChangesAsync();

        return Ok(ToResponseDto(solicitud));
    }

    [HttpPatch("{id:int}/estado")]
    [Authorize(Roles = "Administrador,Operador")]
    public async Task<ActionResult<SolicitudDetalleDto>> CambiarEstado(
        int id,
        SolicitudEstadoUpdateDto dto)
    {
        var solicitud = await _context.Solicitudes
            .Include(x => x.Historial)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (solicitud is null)
            return NotFound("Solicitud no encontrada.");

        if (dto.EstadoNuevo == EstadoSolicitud.Cerrada &&
            string.IsNullOrWhiteSpace(dto.Comentario))
        {
            return BadRequest("Debe ingresar un comentario para cerrar la solicitud.");
        }

        var estadoAnterior = solicitud.Estado;

        if (estadoAnterior == dto.EstadoNuevo)
            return BadRequest("La solicitud ya se encuentra en ese estado.");

        solicitud.Estado = dto.EstadoNuevo;

        if (dto.EstadoNuevo == EstadoSolicitud.Cerrada)
            solicitud.FechaCierre = DateTime.UtcNow;
        else
            solicitud.FechaCierre = null;

        var username = User.FindFirstValue(ClaimTypes.Name) ?? "sistema";

        solicitud.Historial.Add(new SolicitudHistorial
        {
            EstadoAnterior = estadoAnterior,
            EstadoNuevo = dto.EstadoNuevo,
            Usuario = username,
            FechaCambio = DateTime.UtcNow,
            Comentario = dto.Comentario
        });

        await _context.SaveChangesAsync();

        return await GetById(id);
    }

    private static SolicitudResponseDto ToResponseDto(Solicitud solicitud)
    {
        return new SolicitudResponseDto
        {
            Id = solicitud.Id,
            Codigo = solicitud.Codigo,
            Titulo = solicitud.Titulo,
            Descripcion = solicitud.Descripcion,
            Area = solicitud.Area.ToString(),
            Prioridad = solicitud.Prioridad.ToString(),
            Estado = solicitud.Estado.ToString(),
            Responsable = solicitud.Responsable,
            FechaCreacion = solicitud.FechaCreacion,
            FechaVencimiento = solicitud.FechaVencimiento,
            FechaCierre = solicitud.FechaCierre,
            EstaVencida = EstaVencida(solicitud)
        };
    }

    private static bool EstaVencida(Solicitud solicitud)
    {
        return solicitud.FechaVencimiento.HasValue
            && solicitud.FechaVencimiento.Value.Date < DateTime.UtcNow.Date
            && solicitud.Estado != EstadoSolicitud.Cerrada
            && solicitud.Estado != EstadoSolicitud.Cancelada;
    }

    private async Task<string> GenerarCodigoSolicitud()
    {
        var year = DateTime.UtcNow.Year;

        var totalDelAnio = await _context.Solicitudes
            .CountAsync(x => x.FechaCreacion.Year == year);

        return $"SOL-{year}-{totalDelAnio + 1:0000}";
    }
}