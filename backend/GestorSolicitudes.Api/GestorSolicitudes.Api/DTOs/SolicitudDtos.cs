using GestorSolicitudes.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace GestorSolicitudes.Api.DTOs;

public class SolicitudCreateDto
{
    [Required, MaxLength(120)]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    public string Descripcion { get; set; } = string.Empty;

    [Required]
    public AreaSolicitud Area { get; set; }

    [Required]
    public PrioridadSolicitud Prioridad { get; set; }

    [MaxLength(80)]
    public string? Responsable { get; set; }

    public DateTime? FechaVencimiento { get; set; }
}

public class SolicitudUpdateDto
{
    [Required, MaxLength(120)]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    public string Descripcion { get; set; } = string.Empty;

    [Required]
    public AreaSolicitud Area { get; set; }

    [Required]
    public PrioridadSolicitud Prioridad { get; set; }

    [MaxLength(80)]
    public string? Responsable { get; set; }

    public DateTime? FechaVencimiento { get; set; }
}

public class SolicitudEstadoUpdateDto
{
    [Required]
    public EstadoSolicitud EstadoNuevo { get; set; }

    [MaxLength(250)]
    public string? Comentario { get; set; }
}

public class SolicitudResponseDto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string Prioridad { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string? Responsable { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaVencimiento { get; set; }
    public DateTime? FechaCierre { get; set; }
    public bool EstaVencida { get; set; }
}

public class SolicitudHistorialDto
{
    public int Id { get; set; }
    public string EstadoAnterior { get; set; } = string.Empty;
    public string EstadoNuevo { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public DateTime FechaCambio { get; set; }
    public string? Comentario { get; set; }
}

public class SolicitudDetalleDto : SolicitudResponseDto
{
    public List<SolicitudHistorialDto> Historial { get; set; } = new();
}

public class SolicitudQueryDto
{
    public EstadoSolicitud? Estado { get; set; }
    public PrioridadSolicitud? Prioridad { get; set; }
    public string? Texto { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}